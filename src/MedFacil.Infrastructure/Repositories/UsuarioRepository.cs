using MedFacil.Domain.Usuarios;
using MedFacil.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace MedFacil.Infrastructure.Repositories;

public sealed class UsuarioRepository(MedFacilDbContext contexto) : IUsuarioRepository
{
    public Task<Usuario?> ObterPorLogin(string login) =>
        contexto.Usuarios.AsNoTracking().FirstOrDefaultAsync(usuario => usuario.Login == login);
}
