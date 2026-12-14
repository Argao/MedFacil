namespace MedFacil.Infrastructure.ServicoIA;

public sealed class ServicoIAOptions
{
    public const string Secao = "ServicoIA";

    public string Provedor { get; init; } = ProvedoresServicoIA.Simulado;

    public string Modelo { get; init; } = "claude-haiku-5-5";

    public TimeSpan TempoLimite { get; init; } = TimeSpan.FromSeconds(10);
}
