namespace MedFacil.Application.Prontuarios;

public sealed record AcessoProntuarioOutput
{
    public required Guid UsuarioId { get; init; }

    public required string Login { get; init; }

    public required string Tipo { get; init; }

    public required DateTime Em { get; init; }
}
