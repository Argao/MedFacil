namespace MedFacil.Domain.Prontuarios.Auditoria;

public sealed record AcessoProntuario
{
    public required Guid ProntuarioId { get; init; }

    public required Guid PacienteId { get; init; }

    public required Guid UsuarioId { get; init; }

    public required TipoAcessoProntuario Tipo { get; init; }
}
