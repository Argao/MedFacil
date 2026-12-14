using MedFacil.Domain.Usuarios;

namespace MedFacil.Domain.Tests.Fakes;

public sealed class UsuarioRepositoryFake : IUsuarioRepository
{
    private readonly List<Usuario> _usuarios = [];

    public UsuarioRepositoryFake Com(Usuario usuario)
    {
        _usuarios.Add(usuario);
        return this;
    }

    public Task<Usuario?> ObterPorLogin(string login) =>
        Task.FromResult(_usuarios.Find(usuario => usuario.Login == login));
}
