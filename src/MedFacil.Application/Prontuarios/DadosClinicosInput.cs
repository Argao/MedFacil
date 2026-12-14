using MedFacil.Domain.Prontuarios;

namespace MedFacil.Application.Prontuarios;

public sealed record DadosClinicosInput
{
    public required string Queixa { get; init; }

    public required string Exame { get; init; }

    public required string HipoteseDiagnostica { get; init; }

    public required string Conduta { get; init; }

    public DadosClinicos ParaDados() => new()
    {
        Queixa = Queixa.Trim(),
        Exame = Exame.Trim(),
        HipoteseDiagnostica = HipoteseDiagnostica.Trim(),
        Conduta = Conduta.Trim(),
    };
}
