namespace MedFacil.Domain.Usuarios;

public interface IUsuarioRepository
{
    Task<Usuario?> ObterPorLogin(string login);
}
