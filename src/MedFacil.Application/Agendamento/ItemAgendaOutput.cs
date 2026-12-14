using MedFacil.Domain.Consultas;

namespace MedFacil.Application.Agendamento;

public sealed record ItemAgendaOutput
{
    public required Guid ConsultaId { get; init; }

    public required DateTime Inicio { get; init; }

    public required DateTime Fim { get; init; }

    public required Guid PacienteId { get; init; }

    public required string PacienteNome { get; init; }

    public required TipoConsulta Tipo { get; init; }

    public required string Situacao { get; init; }
}
