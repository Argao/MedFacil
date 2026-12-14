using MedFacil.Domain.Usuarios;
using MedFacil.Infrastructure.Acesso;
using Microsoft.Extensions.Time.Testing;
using Microsoft.IdentityModel.JsonWebTokens;

namespace MedFacil.API.Tests.Acesso;

public class GeradorTokenJwtTests
{
    private static readonly DateTimeOffset SextaAsOito = new(2026, 12, 4, 8, 0, 0, TimeSpan.Zero);

    private static readonly JwtOptions Opcoes = new()
    {
        Emissor = "MedFacil",
        Audiencia = "MedFacil.API",
        Chave = "chave-de-teste-com-pelo-menos-32-bytes!",
        ValidadeHoras = 8,
    };

    [Fact]
    public void CA01_TokenTemPerfilMedicoEValidadeDeOitoHoras()
    {
        var medicoId = Guid.NewGuid();
        var usuario = Usuario.DoMedico(new Credencial("ana.souza", "hash"), medicoId);

        var token = new GeradorTokenJwt(Opcoes, new FakeTimeProvider(SextaAsOito)).Gerar(usuario);

        var jwt = new JsonWebTokenHandler().ReadJsonWebToken(token.Token);
        Assert.Equal(PerfilAcesso.Medico, token.Perfil);
        Assert.Equal(SextaAsOito.AddHours(8).UtcDateTime, token.ExpiraEm);
        Assert.Equal(token.ExpiraEm, jwt.ValidTo);
        Assert.Equal("Medico", jwt.GetClaim(ClaimsUsuario.Perfil).Value);
        Assert.Equal(medicoId.ToString(), jwt.GetClaim(ClaimsUsuario.MedicoId).Value);
        Assert.Equal(usuario.Id.ToString(), jwt.Subject);
        Assert.Equal("MedFacil", jwt.Issuer);
    }

    [Fact]
    public void TokenDaSecretariaNaoTemMedicoVinculado()
    {
        var usuario = Usuario.Secretaria(new Credencial("secretaria", "hash"));

        var token = new GeradorTokenJwt(Opcoes, new FakeTimeProvider(SextaAsOito)).Gerar(usuario);

        var jwt = new JsonWebTokenHandler().ReadJsonWebToken(token.Token);
        Assert.Equal("Secretaria", jwt.GetClaim(ClaimsUsuario.Perfil).Value);
        Assert.False(jwt.TryGetClaim(ClaimsUsuario.MedicoId, out _));
    }
}
