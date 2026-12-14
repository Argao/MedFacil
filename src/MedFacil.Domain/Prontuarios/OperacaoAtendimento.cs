namespace MedFacil.Domain.Prontuarios;

public sealed record OperacaoAtendimento
{
    public required Guid ConsultaId { get; init; }

    public required Guid MedicoId { get; init; }

    public required DateTime Em { get; init; }
}
