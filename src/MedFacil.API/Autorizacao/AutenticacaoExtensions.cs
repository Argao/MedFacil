using MedFacil.Domain.Common;
using MedFacil.Infrastructure.Acesso;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;

namespace MedFacil.API.Autorizacao;

public static class AutenticacaoExtensions
{
    public static IServiceCollection AddAutenticacao(this IServiceCollection services, IConfiguration configuracao)
    {
        services.AddSingleton(Secao<JwtOptions>(configuracao, JwtOptions.Secao));
        services.AddSingleton(Secao<IntegracaoOptions>(configuracao, IntegracaoOptions.Secao));
        services.AddHttpContextAccessor();
        services.AddScoped<IUsuarioAtual, UsuarioAtualHttp>();
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
        services.AddSingleton<IConfigureOptions<JwtBearerOptions>, ConfiguracaoJwtBearer>();
        services.AddAuthorizationBuilder().AddPoliticas();
        return services;
    }

    private static T Secao<T>(IConfiguration configuracao, string secao) =>
        configuracao.GetSection(secao).Get<T>() ?? throw new InvalidOperationException($"A seção {secao} não está configurada.");
}
