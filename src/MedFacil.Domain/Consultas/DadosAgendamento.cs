namespace MedFacil.Domain.Consultas;

public sealed record DadosAgendamento
{
    public required Guid PacienteId { get; init; }

    public required Guid MedicoId { get; init; }

    public required DateTime Inicio { get; init; }

    public required TipoConsulta Tipo { get; init; }

    public Guid? ConsultaOrigemId { get; init; }
}
