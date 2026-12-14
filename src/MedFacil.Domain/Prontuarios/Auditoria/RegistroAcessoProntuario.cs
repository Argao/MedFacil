namespace MedFacil.Domain.Prontuarios.Auditoria;

public sealed class RegistroAcessoProntuario
{
    public Guid Id { get; private set; }

    public Guid ProntuarioId { get; private set; }

    public Guid PacienteId { get; private set; }

    public Guid UsuarioId { get; private set; }

    public TipoAcessoProntuario Tipo { get; private set; }

    public DateTime Em { get; private set; }

    private RegistroAcessoProntuario()
    {
    }

    public static RegistroAcessoProntuario Registrar(AcessoProntuario acesso, DateTime em) => new()
    {
        Id = Guid.NewGuid(),
        ProntuarioId = acesso.ProntuarioId,
        PacienteId = acesso.PacienteId,
        UsuarioId = acesso.UsuarioId,
        Tipo = acesso.Tipo,
        Em = em,
    };
}
