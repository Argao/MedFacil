namespace MedFacil.Domain.Consultas;

public sealed record HorarioSolicitado
{
    public required Guid MedicoId { get; init; }

    public required DateTime Inicio { get; init; }

    public Guid? ConsultaRemarcadaId { get; init; }
}
