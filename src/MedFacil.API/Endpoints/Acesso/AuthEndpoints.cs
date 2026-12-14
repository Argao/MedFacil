using MedFacil.Application.Acesso;

namespace MedFacil.API.Endpoints.Acesso;

public static class AuthEndpoints
{
    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder rotas)
    {
        rotas.MapPost("/api/auth/login", Entrar).WithTags("Acesso").AllowAnonymous();
        return rotas;
    }

    private static Task<TokenAcesso> Entrar(LoginInput input, AutenticarUseCase useCase) => useCase.Executar(input);
}
