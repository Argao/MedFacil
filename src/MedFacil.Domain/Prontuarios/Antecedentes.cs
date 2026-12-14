namespace MedFacil.Domain.Prontuarios;

public sealed record Antecedentes
{
    public static Antecedentes Nenhum => new() { Alergias = string.Empty, Doencas = string.Empty, Medicamentos = string.Empty };

    public required string Alergias { get; init; }

    public required string Doencas { get; init; }

    public required string Medicamentos { get; init; }
}
