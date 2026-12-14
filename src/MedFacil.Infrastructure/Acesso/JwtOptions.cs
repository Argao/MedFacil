namespace MedFacil.Infrastructure.Acesso;

public sealed class JwtOptions
{
    public const string Secao = "Jwt";

    public required string Emissor { get; init; }

    public required string Audiencia { get; init; }

    public required string Chave { get; init; }

    public int ValidadeHoras { get; init; } = 8;
}
