using MedFacil.Domain.Assistente.IA;

namespace MedFacil.API.Tests.ServicoIA;

public static class ContextosDeTeste
{
    public static ContextoInterpretacao Com(string mensagem) => new()
    {
        PacienteNome = "Carla Mendes",
        MedicoNome = "Dra. Ana Souza",
        DataHoraConsulta = new DateTime(2026, 12, 7, 9, 0, 0),
        Mensagem = mensagem,
        HorariosOferecidos = [],
    };
}
