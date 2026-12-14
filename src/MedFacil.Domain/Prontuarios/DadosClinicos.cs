namespace MedFacil.Domain.Prontuarios;

public sealed record DadosClinicos
{
    public required string Queixa { get; init; }

    public required string Exame { get; init; }

    public required string HipoteseDiagnostica { get; init; }

    public required string Conduta { get; init; }
}
