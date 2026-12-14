using MedFacil.Domain.Usuarios;
using MedFacil.Infrastructure.Persistence;
using MedFacil.Infrastructure.Repositories;

namespace MedFacil.API.Tests.Persistencia;

public sealed class UsuarioRepositoryTests : IDisposable
{
    private readonly BancoEmMemoria _banco = new();

    [Fact]
    public async Task UsuariosIniciaisExistemComPerfil()
    {
        using var contexto = _banco.NovoContexto();
        var repositorio = new UsuarioRepository(contexto);

        var secretaria = await repositorio.ObterPorLogin("secretaria");
        var ana = await repositorio.ObterPorLogin("ana.souza");
        var bruno = await repositorio.ObterPorLogin("bruno.lima");

        Assert.Equal(PerfilAcesso.Secretaria, secretaria!.Perfil);
        Assert.Null(secretaria.MedicoId);
        Assert.Equal((PerfilAcesso.Medico, DadosIniciais.AnaSouzaId), (ana!.Perfil, ana.MedicoId!.Value));
        Assert.Equal((PerfilAcesso.Medico, DadosIniciais.BrunoLimaId), (bruno!.Perfil, bruno.MedicoId!.Value));
    }

    [Fact]
    public async Task LoginInexistenteNaoEncontraUsuario()
    {
        using var contexto = _banco.NovoContexto();

        Assert.Null(await new UsuarioRepository(contexto).ObterPorLogin("ninguem"));
    }

    public void Dispose() => _banco.Dispose();
}
