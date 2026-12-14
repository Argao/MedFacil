using Anthropic;
using Anthropic.Models.Beta.Messages;
using MedFacil.Domain.Assistente.IA;

namespace MedFacil.Infrastructure.ServicoIA;

public sealed class ClaudeServicoIAConcreteAdapter(AnthropicClient cliente, ServicoIAOptions opcoes) : IServicoIAAdapter
{
    private const int MaximoDeTokens = 2048;

    public async Task<InterpretacaoMensagem> Interpretar(ContextoInterpretacao contexto)
    {
        var resposta = await Enviar(Requisicao(contexto));
        return resposta.StopReason == BetaStopReason.Refusal
            ? new InterpretacaoMensagem(IntencaoPaciente.Outro, null)
            : RespostaInterpretacao.Converter(TextoDe(resposta));
    }

    private MessageCreateParams Requisicao(ContextoInterpretacao contexto) => new()
    {
        Model = opcoes.Modelo,
        MaxTokens = MaximoDeTokens,
        System = PromptInterpretacao.Sistema,
        OutputConfig = new BetaOutputConfig
        {
            Effort = Effort.Low,
            Format = new BetaJsonOutputFormat { Schema = RespostaInterpretacao.Esquema() },
        },
        Messages = [new BetaUserMessageParam { Content = PromptInterpretacao.Montar(contexto) }],
    };

    private async Task<BetaMessage> Enviar(MessageCreateParams requisicao)
    {
        try
        {
            return await cliente.Beta.Messages.Create(requisicao);
        }
        catch (Exception erro) when (TraducaoErrosClaudeApi.MotivoDe(erro) is { } motivo)
        {
            throw new ServicoIAIndisponivelException(motivo);
        }
    }

    private static string TextoDe(BetaMessage resposta) =>
        string.Concat(resposta.Content.Select(bloco => bloco.Value).OfType<BetaTextBlock>().Select(texto => texto.Text));
}
