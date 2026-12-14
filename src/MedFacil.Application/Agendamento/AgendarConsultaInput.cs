using MedFacil.Domain.Consultas;

namespace MedFacil.Application.Agendamento;

public sealed record AgendarConsultaInput
{
    public required Guid PacienteId { get; init; }

    public required Guid MedicoId { get; init; }

    public required DateTime Inicio { get; init; }

    public required TipoConsulta Tipo { get; init; }

    public Guid? ConsultaOrigemId { get; init; }

    public DadosAgendamento ParaDados() => new()
    {
        PacienteId = PacienteId,
        MedicoId = MedicoId,
        Inicio = Inicio,
        Tipo = Tipo,
        ConsultaOrigemId = ConsultaOrigemId,
    };
}
