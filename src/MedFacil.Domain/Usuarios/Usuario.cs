namespace MedFacil.Domain.Usuarios;

public sealed class Usuario
{
    public Guid Id { get; private set; }

    public string Login { get; private set; } = string.Empty;

    public string SenhaHash { get; private set; } = string.Empty;

    public PerfilAcesso Perfil { get; private set; }

    public Guid? MedicoId { get; private set; }

    private Usuario()
    {
    }

    private Usuario(Credencial credencial, PerfilAcesso perfil)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(credencial.Login);
        ArgumentException.ThrowIfNullOrWhiteSpace(credencial.SenhaHash);
        Id = Guid.NewGuid();
        Login = credencial.Login;
        SenhaHash = credencial.SenhaHash;
        Perfil = perfil;
    }

    public static Usuario Secretaria(Credencial credencial) => new(credencial, PerfilAcesso.Secretaria);

    public static Usuario DoMedico(Credencial credencial, Guid medicoId) =>
        new(credencial, PerfilAcesso.Medico) { MedicoId = medicoId };
}
