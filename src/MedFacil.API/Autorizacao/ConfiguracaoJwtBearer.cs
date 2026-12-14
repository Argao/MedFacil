using MedFacil.Infrastructure.Acesso;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace MedFacil.API.Autorizacao;

public sealed class ConfiguracaoJwtBearer(JwtOptions opcoes, TimeProvider relogio) : IConfigureNamedOptions<JwtBearerOptions>
{
    public void Configure(string? name, JwtBearerOptions options) => Configure(options);

    public void Configure(JwtBearerOptions options)
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer = opcoes.Emissor,
            ValidAudience = opcoes.Audiencia,
            IssuerSigningKey = GeradorTokenJwt.ChaveDeAssinatura(opcoes),
            NameClaimType = ClaimsUsuario.UsuarioId,
            RoleClaimType = ClaimsUsuario.Perfil,
            LifetimeValidator = (inicio, fim, _, _) => Vigente(new Validade(inicio, fim)),
        };
    }

    private bool Vigente(Validade validade)
    {
        var agora = relogio.GetUtcNow().UtcDateTime;
        return validade.Inicio <= agora && agora < validade.Fim;
    }

    private sealed record Validade(DateTime? Inicio, DateTime? Fim);
}
