namespace MedFacil.Domain.Consultas.Services;

public sealed record BuscaHorarios(Guid MedicoId, DateTime APartirDe)
{
    public Guid? ConsultaIgnoradaId { get; init; }
}
