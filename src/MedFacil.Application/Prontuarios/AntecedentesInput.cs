using MedFacil.Domain.Prontuarios;

namespace MedFacil.Application.Prontuarios;

public sealed record AntecedentesInput
{
    public required string Alergias { get; init; }

    public required string Doencas { get; init; }

    public required string Medicamentos { get; init; }

    public Antecedentes ParaAntecedentes() => new()
    {
        Alergias = Alergias.Trim(),
        Doencas = Doencas.Trim(),
        Medicamentos = Medicamentos.Trim(),
    };
}
