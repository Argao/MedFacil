using System.Text.Json;
using MedFacil.Domain.Assistente.IA;

namespace MedFacil.Infrastructure.ServicoIA;

public static class RespostaInterpretacao
{
    private static readonly IReadOnlyDictionary<string, IntencaoPaciente> IntencoesPorNome =
        Enum.GetValues<IntencaoPaciente>().ToDictionary(intencao => intencao.ToString());

    private static readonly JsonSerializerOptions Opcoes = new(JsonSerializerDefaults.Web);

    public static Dictionary<string, JsonElement> Esquema() => new()
    {
        ["type"] = JsonSerializer.SerializeToElement("object"),
        ["properties"] = JsonSerializer.SerializeToElement(new
        {
            intencao = new { type = "string", @enum = IntencoesPorNome.Keys },
            horarioEscolhido = new { anyOf = new object[] { new { type = "integer" }, new { type = "null" } } },
        }),
        ["required"] = JsonSerializer.SerializeToElement(new[] { "intencao", "horarioEscolhido" }),
        ["additionalProperties"] = JsonSerializer.SerializeToElement(false),
    };

    public static InterpretacaoMensagem Converter(string json)
    {
        var resposta = Ler(json) ?? throw new ServicoIAIndisponivelException("a resposta veio vazia");
        var intencao = IntencoesPorNome.GetValueOrDefault(resposta.Intencao ?? string.Empty, IntencaoPaciente.Outro);
        return new InterpretacaoMensagem(intencao, resposta.HorarioEscolhido);
    }

    private static RespostaJson? Ler(string json)
    {
        try
        {
            return JsonSerializer.Deserialize<RespostaJson>(json, Opcoes);
        }
        catch (JsonException)
        {
            throw new ServicoIAIndisponivelException("a resposta não é um JSON válido");
        }
    }

    private sealed record RespostaJson(string? Intencao, int? HorarioEscolhido);
}
