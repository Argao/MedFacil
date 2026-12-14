using MedFacil.Infrastructure.ServicoIA;

namespace MedFacil.API.Tests.ServicoIA;

public class TraducaoErrosClaudeApiTests
{
    [Fact]
    public void RN28_FalhaDeConexaoViraServicoIndisponivel() =>
        Assert.Equal("falha de conexão com a Claude API", TraducaoErrosClaudeApi.MotivoDe(new HttpRequestException()));

    [Fact]
    public void RN28_TempoEsgotadoViraServicoIndisponivel() =>
        Assert.Equal("tempo esgotado", TraducaoErrosClaudeApi.MotivoDe(new TaskCanceledException()));

    [Fact]
    public void ErroSemTraducaoNaoEhConvertido() =>
        Assert.Null(TraducaoErrosClaudeApi.MotivoDe(new InvalidOperationException()));
}
