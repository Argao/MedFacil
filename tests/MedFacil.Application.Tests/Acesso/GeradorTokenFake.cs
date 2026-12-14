using MedFacil.Application.Acesso;
using MedFacil.Domain.Usuarios;

namespace MedFacil.Application.Tests.Acesso;

public sealed class GeradorTokenFake : IGeradorToken
{
    public static readonly DateTime ExpiraEm = new(2026, 12, 4, 16, 0, 0);

    public TokenAcesso Gerar(Usuario usuario) => new() { Token = $"token-{usuario.Login}", ExpiraEm = ExpiraEm, Perfil = usuario.Perfil };
}
