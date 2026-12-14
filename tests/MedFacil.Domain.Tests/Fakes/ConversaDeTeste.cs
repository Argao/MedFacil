using MedFacil.Domain.Assistente;

namespace MedFacil.Domain.Tests.Fakes;

public static class ConversaDeTeste
{
    public const string Telefone = "11987654321";

    public static readonly DateTime SextaAsOito = RelogioDeTeste.SextaAsOito;

    public static readonly DateTime SegundaAsNove = new(2026, 12, 7, 9, 0, 0);

    public static ConversaAgendamento AguardandoResposta(Guid consultaId, DateTime inicioConsulta) =>
        ConversaAgendamento.Abrir(Abertura(consultaId, inicioConsulta));

    public static ConversaAgendamento AguardandoResposta() => AguardandoResposta(Guid.NewGuid(), SegundaAsNove);

    public static DadosAberturaConversa Abertura(Guid consultaId, DateTime inicioConsulta) => new()
    {
        Telefone = Telefone,
        AbertaEm = SextaAsOito,
        PacienteId = Guid.NewGuid(),
        ConsultaId = consultaId,
        Resumo = new ResumoConsulta
        {
            PacienteNome = "Carla Mendes",
            MedicoId = Guid.NewGuid(),
            MedicoNome = "Dra. Ana Souza",
            InicioConsulta = inicioConsulta,
        },
    };
}
