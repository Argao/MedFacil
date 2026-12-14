namespace MedFacil.Application.Assistente;

public sealed record AlertaFaltasOutput
{
    public required Guid PacienteId { get; init; }

    public required string PacienteNome { get; init; }

    public required int Faltas { get; init; }
}
