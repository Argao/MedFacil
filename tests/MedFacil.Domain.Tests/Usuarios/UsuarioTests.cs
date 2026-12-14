using MedFacil.Domain.Usuarios;

namespace MedFacil.Domain.Tests.Usuarios;

public class UsuarioTests
{
    private static readonly Credencial Credencial = new("ana.souza", "hash");

    [Fact]
    public void UsuarioDoMedicoTemPerfilMedicoEOMedicoVinculado()
    {
        var medicoId = Guid.NewGuid();

        var usuario = Usuario.DoMedico(Credencial, medicoId);

        Assert.Equal(PerfilAcesso.Medico, usuario.Perfil);
        Assert.Equal(medicoId, usuario.MedicoId);
        Assert.Equal("ana.souza", usuario.Login);
        Assert.Equal("hash", usuario.SenhaHash);
    }

    [Fact]
    public void SecretariaNaoTemMedicoVinculado()
    {
        var usuario = Usuario.Secretaria(Credencial with { Login = "secretaria" });

        Assert.Equal(PerfilAcesso.Secretaria, usuario.Perfil);
        Assert.Null(usuario.MedicoId);
    }

    [Fact]
    public void LoginVazioEhRecusado() =>
        Assert.Throws<ArgumentException>(() => Usuario.Secretaria(Credencial with { Login = " " }));
}
