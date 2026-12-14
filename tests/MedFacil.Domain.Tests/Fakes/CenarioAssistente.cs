using MedFacil.Domain.Assistente;
using MedFacil.Domain.Assistente.Comandos;
using MedFacil.Domain.Assistente.IA;
using MedFacil.Domain.Assistente.Tratamentos;
using MedFacil.Domain.Consultas;
using MedFacil.Domain.Consultas.Factories;
using MedFacil.Domain.Consultas.Services;
using MedFacil.Domain.Medicos;
using MedFacil.Domain.Tests.Fakes;

namespace MedFacil.Domain.Tests.Fakes;

public sealed class CenarioAssistente
{
    public static readonly DateTime SextaAsOito = RelogioDeTeste.SextaAsOito;

    public static readonly DateTime SegundaAsNove = ConsultaBuilder.SegundaAsNove;

    public static readonly DateTime TercaAsDez = new(2026, 12, 8, 10, 0, 0);

    public Guid PacienteId { get; } = Guid.NewGuid();

    public Medico Medico { get; init; } = MedicoDeTeste.ComExpedientePadrao();

    public ConsultaRepositoryFake Consultas { get; } = new();

    public ConfirmarConsultaConcreteCommand Confirmar => new(Consultas);

    public CancelarConsultaConcreteCommand Cancelar => new(Agendamento, Consultas);

    public RemarcarConsultaConcreteCommand Remarcar => new(new RemarcacaoService(Disponibilidade, RelogioDeTeste.NaSextaAsOito()), Consultas);

    public AgendaCommandInvoker Comandos => new([Confirmar, Cancelar, Remarcar]);

    public HorariosLivresService HorariosLivres => new(new MedicoRepositoryFake().Com(Medico), Consultas);

    public TratamentoIntencaoResolver Tratamentos => new(
    [
        new TratarConfirmacaoConcreteStrategy(Comandos),
        new TratarCancelamentoConcreteStrategy(Comandos),
        new TratarRemarcacaoConcreteStrategy(HorariosLivres),
        new TratarEscolhaHorarioConcreteStrategy(Comandos),
        new TratarOutroConcreteStrategy(),
    ]);

    private DisponibilidadeAgendaService Disponibilidade => new(new MedicoRepositoryFake().Com(Medico), Consultas);

    private AgendamentoService Agendamento => new(Disponibilidade, new ConsultaFactoryResolver(
    [
        new PrimeiraConsultaFactoryConcreteCreator(RelogioDeTeste.NaSextaAsOito(), new PacienteRepositoryFake().Com(PacienteId)),
        new RetornoFactoryConcreteCreator(RelogioDeTeste.NaSextaAsOito(), Consultas),
    ]));

    public Consulta Consulta(Func<ConsultaBuilder, ConsultaBuilder> ajuste)
    {
        var consulta = ajuste(new ConsultaBuilder().DoMedico(Medico.Id).DoPaciente(PacienteId)).Criar();
        Consultas.Com(consulta);
        return consulta;
    }

    public ConversaAgendamento ConversaSobre(Consulta consulta)
    {
        var dados = ConversaDeTeste.Abertura(consulta.Id, consulta.Periodo.Inicio);
        return ConversaAgendamento.Abrir(dados with { PacienteId = PacienteId, Resumo = dados.Resumo! with { MedicoId = Medico.Id } });
    }

    public AtendimentoMensagem Atendimento(ConversaAgendamento conversa, InterpretacaoMensagem interpretacao) => new()
    {
        Conversa = conversa,
        Interpretacao = interpretacao,
        Agora = SextaAsOito,
    };
}
