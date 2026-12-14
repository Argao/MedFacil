using Anthropic.Exceptions;

namespace MedFacil.Infrastructure.ServicoIA;

public static class TraducaoErrosClaudeApi
{
    private static readonly IReadOnlyList<(Type Tipo, Func<Exception, string> Descrever)> DoMaisEspecificoAoMaisGenerico =
    [
        Traducao<AnthropicRateLimitException>(_ => "limite de requisições da Claude API atingido"),
        Traducao<AnthropicUnauthorizedException>(_ => "credencial da Claude API ausente ou inválida"),
        Traducao<AnthropicApiException>(erro => $"a Claude API devolveu o status {(int)erro.StatusCode}"),
        Traducao<AnthropicException>(erro => erro.Message),
        Traducao<HttpRequestException>(_ => "falha de conexão com a Claude API"),
        Traducao<OperationCanceledException>(_ => "tempo esgotado"),
    ];

    public static string? MotivoDe(Exception erro) =>
        DoMaisEspecificoAoMaisGenerico
            .Where(traducao => traducao.Tipo.IsInstanceOfType(erro))
            .Select(traducao => traducao.Descrever(erro))
            .FirstOrDefault();

    private static (Type, Func<Exception, string>) Traducao<TExcecao>(Func<TExcecao, string> descrever)
        where TExcecao : Exception =>
        (typeof(TExcecao), erro => descrever((TExcecao)erro));
}
