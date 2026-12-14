using MedFacil.Domain.Assistente.Etapas;
using MedFacil.Domain.Assistente.Eventos;
using MedFacil.Domain.Assistente.IA;
using MedFacil.Domain.Common;
using MedFacil.Domain.Common.Eventos;

namespace MedFacil.Domain.Assistente;

public sealed class ConversaAgendamento : AgregadoRaizSubject
{
    private static readonly TimeSpan AntecedenciaMinimaParaAlterar = TimeSpan.FromHours(24);

    private readonly List<MensagemConversa> _mensagens = [];

    private readonly List<HorarioOferecido> _horariosOferecidos = [];

    private readonly List<AcaoAssistente> _acoes = [];

    public Guid Id { get; private set; }

    public string Telefone { get; private set; } = string.Empty;

    public Guid? PacienteId { get; private set; }

    public Guid? ConsultaId { get; private set; }

    public ResumoConsulta? Resumo { get; private set; }

    public EtapaConversaState Etapa { get; private set; } = EtapasConversa.AguardandoResposta;

    public string? MotivoEncaminhamento { get; private set; }

    public bool PacienteComHistoricoDeFaltas { get; private set; }

    public DateTime AbertaEm { get; private set; }

    public IReadOnlyCollection<MensagemConversa> Mensagens => _mensagens.AsReadOnly();

    public IReadOnlyCollection<HorarioOferecido> HorariosOferecidos => _horariosOferecidos.AsReadOnly();

    public IReadOnlyCollection<AcaoAssistente> Acoes => _acoes.AsReadOnly();

    public bool AguardaAssistente => Etapa.AguardaAssistente;

    private ConversaAgendamento()
    {
    }

    public static ConversaAgendamento Abrir(DadosAberturaConversa dados)
    {
        var conversa = new ConversaAgendamento
        {
            Id = Guid.NewGuid(),
            Telefone = dados.Telefone,
            PacienteId = dados.PacienteId,
            ConsultaId = dados.ConsultaId,
            Resumo = dados.Resumo,
            PacienteComHistoricoDeFaltas = dados.PacienteComHistoricoDeFaltas,
            AbertaEm = dados.AbertaEm,
        };
        conversa.EncaminharSeNaoHouverOQueAtender(dados);
        return conversa;
    }

    public void ReceberMensagem(string texto, DateTime em) =>
        _mensagens.Add(new MensagemConversa { Autor = AutorMensagem.Paciente, Texto = texto, Em = em });

    public void Responder(string texto, DateTime em)
    {
        _mensagens.Add(new MensagemConversa { Autor = AutorMensagem.Assistente, Texto = texto, Em = em });
        Registrar(new AssistenteRespondeu(Telefone, texto));
    }

    public void OferecerHorarios(IReadOnlyList<DateTime> horarios, DateTime em)
    {
        Etapa = Etapa.OferecerHorarios();
        _horariosOferecidos.Clear();
        _horariosOferecidos.AddRange(horarios.Select((inicio, indice) => new HorarioOferecido(indice + 1, inicio)));
        RegistrarAcao(new AcaoAssistente { Tipo = TipoAcao.OfertaHorarios, ExecutadaEm = em, ConsultaId = ConsultaId });
    }

    public DateTime HorarioEscolhido(int? numero)
    {
        Etapa.GarantirQueAguardaEscolha();
        return _horariosOferecidos.Find(horario => horario.Numero == numero)?.Inicio
            ?? throw new EscolhaInvalidaException(numero);
    }

    public void RegistrarAcao(AcaoAssistente acao) => _acoes.Add(acao);

    public void Concluir(AcaoAssistente acao, string resposta)
    {
        Etapa = Etapa.Encerrar();
        RegistrarAcao(acao);
        Responder(resposta, acao.ExecutadaEm);
    }

    public void Encaminhar(string motivo, DateTime em)
    {
        Etapa = Etapa.Encaminhar();
        MotivoEncaminhamento = motivo;
        RegistrarAcao(new AcaoAssistente { Tipo = TipoAcao.Encaminhamento, ExecutadaEm = em, ConsultaId = ConsultaId });
    }

    public AcaoAssistente Acao(Guid acaoId) =>
        _acoes.Find(acao => acao.Id == acaoId) ?? throw new EntidadeNaoEncontradaException("Ação da assistente", acaoId);

    public void MarcarAcaoDesfeita(Guid acaoId, DateTime em) => Acao(acaoId).MarcarDesfeita(em);

    public void GarantirAntecedenciaParaAlterar(DateTime agora)
    {
        if (ResumoAtendido().InicioConsulta - agora < AntecedenciaMinimaParaAlterar)
            throw new ForaDoPrazoDaAssistenteException();
    }

    public ContextoInterpretacao ContextoPara(string mensagem) => new()
    {
        PacienteNome = ResumoAtendido().PacienteNome,
        MedicoNome = ResumoAtendido().MedicoNome,
        DataHoraConsulta = ResumoAtendido().InicioConsulta,
        Mensagem = mensagem,
        HorariosOferecidos = _horariosOferecidos.Select(horario => horario.Inicio).ToList(),
    };

    public ResumoConsulta ResumoAtendido() =>
        Resumo ?? throw new InvalidOperationException("A conversa não tem consulta atendida.");

    private void EncaminharSeNaoHouverOQueAtender(DadosAberturaConversa dados)
    {
        var motivo = MotivoSemAtendimento(dados);
        if (motivo is not null)
            Encaminhar(motivo, dados.AbertaEm);
    }

    private static string? MotivoSemAtendimento(DadosAberturaConversa dados) =>
        dados.PacienteId is null ? "O telefone não é de nenhum paciente cadastrado."
        : dados.Resumo is null ? "O paciente não tem consulta agendada ou confirmada."
        : null;
}
