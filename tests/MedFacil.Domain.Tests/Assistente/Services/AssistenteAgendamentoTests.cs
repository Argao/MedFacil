using MedFacil.Domain.Assistente;
using MedFacil.Domain.Assistente.Etapas;
using MedFacil.Domain.Assistente.IA;
using MedFacil.Domain.Assistente.Services;
using MedFacil.Domain.Consultas.Situacoes;
using MedFacil.Domain.Tests.Fakes;

namespace MedFacil.Domain.Tests.Assistente.Services;

public class AssistenteAgendamentoTests
{
    private static readonly DateTime Sexta = CenarioAssistente.SextaAsOito;

    private readonly CenarioAssistente _cenario = new();

    [Fact]
    public async Task CA01_ConfirmoConfirmaERegistraMensagemEResposta()
    {
        var consulta = _cenario.Consulta(builder => builder);
        var conversa = _cenario.ConversaSobre(consulta);

        await Assistente(ServicoIAFake.Responde(IntencaoPaciente.Confirmar)).Atender(conversa, Mensagem(conversa, "Confirmo, estarei lá"));

        Assert.Same(SituacoesConsulta.Confirmada, consulta.Situacao);
        Assert.Equal([AutorMensagem.Paciente, AutorMensagem.Assistente], conversa.Mensagens.Select(mensagem => mensagem.Autor));
    }

    [Fact]
    public async Task CA03_PedidoForaDoPrazoEncaminha()
    {
        var consulta = _cenario.Consulta(builder => builder.ComInicio(Sexta.AddHours(10)));
        var conversa = _cenario.ConversaSobre(consulta);

        await Assistente(ServicoIAFake.Responde(IntencaoPaciente.Cancelar)).Atender(conversa, Mensagem(conversa, "Quero cancelar"));

        Assert.Same(SituacoesConsulta.Agendada, consulta.Situacao);
        Assert.Same(EtapasConversa.Encaminhada, conversa.Etapa);
        Assert.Contains("24 horas", conversa.MotivoEncaminhamento);
    }

    [Fact]
    public async Task CA06_HorarioOcupadoEncaminha()
    {
        var consulta = _cenario.Consulta(builder => builder);
        var conversa = _cenario.ConversaSobre(consulta);
        conversa.OferecerHorarios([Sexta.AddMinutes(30), Sexta.AddHours(1)], Sexta);
        _cenario.Consulta(builder => builder.DoPaciente(Guid.NewGuid()).ComInicio(Sexta.AddHours(1)));

        await Assistente(ServicoIAFake.Responde(IntencaoPaciente.EscolherHorario, 2)).Atender(conversa, Mensagem(conversa, "2"));

        Assert.Equal(CenarioAssistente.SegundaAsNove, consulta.Periodo.Inicio);
        Assert.Same(EtapasConversa.Encaminhada, conversa.Etapa);
    }

    [Fact]
    public async Task CA07_MensagemAmbiguaEncaminhaSemMudarAConsulta()
    {
        var consulta = _cenario.Consulta(builder => builder);
        var conversa = _cenario.ConversaSobre(consulta);

        await Assistente(ServicoIAFake.Responde(IntencaoPaciente.Outro)).Atender(conversa, Mensagem(conversa, "talvez, não sei"));

        Assert.Same(SituacoesConsulta.Agendada, consulta.Situacao);
        Assert.Same(EtapasConversa.Encaminhada, conversa.Etapa);
        Assert.Equal(0, _cenario.Consultas.Atualizacoes);
    }

    [Fact]
    public async Task CA09_ServicoIndisponivelEncaminha()
    {
        var conversa = _cenario.ConversaSobre(_cenario.Consulta(builder => builder));

        await Assistente(ServicoIAFake.Indisponivel()).Atender(conversa, Mensagem(conversa, "Confirmo"));

        Assert.Same(EtapasConversa.Encaminhada, conversa.Etapa);
        Assert.Contains("serviço de IA", conversa.MotivoEncaminhamento);
    }

    [Fact]
    public async Task CA10_ConversaEncaminhadaNaoChamaAIA()
    {
        var conversa = _cenario.ConversaSobre(_cenario.Consulta(builder => builder));
        conversa.Encaminhar("Mensagem não compreendida.", Sexta);
        var servico = ServicoIAFake.Responde(IntencaoPaciente.Confirmar);

        await Assistente(servico).Atender(conversa, Mensagem(conversa, "Confirmo"));

        Assert.Empty(servico.Contextos);
        Assert.Equal(AutorMensagem.Paciente, Assert.Single(conversa.Mensagens).Autor);
    }

    [Fact]
    public async Task CA11_ServicoRecebeOContextoDaConversa()
    {
        var conversa = _cenario.ConversaSobre(_cenario.Consulta(builder => builder));
        var servico = ServicoIAFake.Responde(IntencaoPaciente.Outro);

        await Assistente(servico).Atender(conversa, Mensagem(conversa, "Posso levar acompanhante?"));

        var contexto = Assert.Single(servico.Contextos);
        Assert.Equal(("Carla Mendes", "Dra. Ana Souza"), (contexto.PacienteNome, contexto.MedicoNome));
        Assert.Equal((CenarioAssistente.SegundaAsNove, "Posso levar acompanhante?"), (contexto.DataHoraConsulta, contexto.Mensagem));
    }

    private AssistenteAgendamento Assistente(ServicoIAFake servico) => new(servico, _cenario.Tratamentos);

    private static MensagemRecebida Mensagem(ConversaAgendamento conversa, string texto) =>
        new() { Telefone = conversa.Telefone, Texto = texto, RecebidaEm = Sexta };
}
