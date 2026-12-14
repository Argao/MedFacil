using MedFacil.API.Tests.Infraestrutura;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace MedFacil.API.Tests.Acesso;

public class CoberturaAutorizacaoTests : ApiTestBase
{
    private static readonly string[] RotasAnonimas = ["api/auth/login", "api/assistente/mensagens", "openapi/{documentName}.json"];

    [Fact]
    public void RN32_TodaRotaTemPoliticaDePerfilExcetoLoginWebhookEDocumentacao()
    {
        var rotas = Factory.Services.GetRequiredService<EndpointDataSource>().Endpoints.OfType<RouteEndpoint>().ToList();

        var semPolitica = rotas.Where(rota => !TemPolitica(rota) && !EhAnonima(rota)).Select(Padrao);
        var anonimas = rotas.Where(EhAnonima).Select(Padrao);

        Assert.Empty(semPolitica);
        Assert.Equal(RotasAnonimas.Order(), anonimas.Order());
        Assert.Contains("api/consultas/{id:guid}/realizacao", rotas.Select(Padrao));
    }

    private static bool TemPolitica(RouteEndpoint rota) =>
        rota.Metadata.GetOrderedMetadata<IAuthorizeData>().Any(autorizacao => autorizacao.Policy is not null);

    private static bool EhAnonima(RouteEndpoint rota) => rota.Metadata.GetMetadata<IAllowAnonymous>() is not null;

    private static string Padrao(RouteEndpoint rota) => rota.RoutePattern.RawText!.TrimStart('/');
}
