using MedFacil.Domain.Prontuarios;

namespace MedFacil.Application.Prontuarios;

public sealed record AntecedentesOutput
{
    public required string Alergias { get; init; }

    public required string Doencas { get; init; }

    public required string Medicamentos { get; init; }

    public static AntecedentesOutput De(Antecedentes antecedentes) => new()
    {
        Alergias = antecedentes.Alergias,
        Doencas = antecedentes.Doencas,
        Medicamentos = antecedentes.Medicamentos,
    };
}
