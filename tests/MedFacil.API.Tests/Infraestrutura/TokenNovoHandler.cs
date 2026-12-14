using System.Net.Http.Headers;

namespace MedFacil.API.Tests.Infraestrutura;

public sealed class TokenNovoHandler(Func<string> gerarToken) : DelegatingHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", gerarToken());
        return base.SendAsync(request, cancellationToken);
    }
}
