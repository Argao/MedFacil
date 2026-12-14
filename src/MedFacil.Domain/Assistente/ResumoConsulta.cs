namespace MedFacil.Domain.Assistente;

public sealed record ResumoConsulta
{
    public required string PacienteNome { get; init; }

    public required Guid MedicoId { get; init; }

    public required string MedicoNome { get; init; }

    public required DateTime InicioConsulta { get; init; }
}
