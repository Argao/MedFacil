using System.Security.Cryptography;
using System.Text;

namespace MedFacil.API.Autorizacao;

public sealed class ChaveIntegracaoFilter(IntegracaoOptions opcoes) : IEndpointFilter
{
    public const string Cabecalho = "X-Chave-Integracao";

    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next) =>
        ChaveConfere(context.HttpContext.Request.Headers[Cabecalho].ToString())
            ? await next(context)
            : Results.Unauthorized();

    private bool ChaveConfere(string informada) =>
        CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(informada), Encoding.UTF8.GetBytes(opcoes.ChaveMensagens));
}
