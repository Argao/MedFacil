namespace MedFacil.API.Workers;

public sealed class LembretesOptions
{
    public const string Secao = "Lembretes";

    public bool EnvioAutomatico { get; init; } = true;

    public TimeSpan Intervalo { get; init; } = TimeSpan.FromMinutes(1);
}
