using MedFacil.Domain.Usuarios;

namespace MedFacil.Application.Acesso;

public sealed class VerificacaoCredenciaisService(IUsuarioRepository usuarios, ISenhaHasher hasher)
    : IVerificacaoCredenciaisService
{
    public async Task<Usuario> Verificar(LoginInput login)
    {
        var usuario = await usuarios.ObterPorLogin(login.Login) ?? throw new CredenciaisInvalidasException();
        if (!hasher.Confere(new SenhaInformada(usuario.SenhaHash, login.Senha)))
            throw new CredenciaisInvalidasException();
        return usuario;
    }
}
