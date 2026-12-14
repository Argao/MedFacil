using System.Text;
using MedFacil.Application.Acesso;
using MedFacil.Domain.Usuarios;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace MedFacil.Infrastructure.Acesso;

public sealed class GeradorTokenJwt(JwtOptions opcoes, TimeProvider relogio) : IGeradorToken
{
    private readonly JsonWebTokenHandler _handler = new();

    public static SymmetricSecurityKey ChaveDeAssinatura(JwtOptions opcoes) => new(Encoding.UTF8.GetBytes(opcoes.Chave));

    public TokenAcesso Gerar(Usuario usuario)
    {
        var agora = relogio.GetUtcNow().UtcDateTime;
        var expiraEm = agora.AddHours(opcoes.ValidadeHoras);
        var token = _handler.CreateToken(new SecurityTokenDescriptor
        {
            Issuer = opcoes.Emissor,
            Audience = opcoes.Audiencia,
            IssuedAt = agora,
            NotBefore = agora,
            Expires = expiraEm,
            Claims = ClaimsDe(usuario),
            SigningCredentials = new SigningCredentials(ChaveDeAssinatura(opcoes), SecurityAlgorithms.HmacSha256),
        });
        return new TokenAcesso { Token = token, ExpiraEm = expiraEm, Perfil = usuario.Perfil };
    }

    private static Dictionary<string, object> ClaimsDe(Usuario usuario)
    {
        var claims = new Dictionary<string, object>
        {
            [ClaimsUsuario.UsuarioId] = usuario.Id.ToString(),
            [ClaimsUsuario.Perfil] = usuario.Perfil.ToString(),
        };
        if (usuario.MedicoId is { } medicoId)
            claims[ClaimsUsuario.MedicoId] = medicoId.ToString();
        return claims;
    }
}
