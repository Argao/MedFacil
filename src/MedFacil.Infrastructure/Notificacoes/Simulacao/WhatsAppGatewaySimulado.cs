using MedFacil.Infrastructure.Notificacoes.WhatsApp;
using Microsoft.Extensions.Logging;

namespace MedFacil.Infrastructure.Notificacoes.Simulacao;

public sealed class WhatsAppGatewaySimulado(CaixaSaidaSimulada caixaSaida, ILogger<WhatsAppGatewaySimulado> logger)
    : IWhatsAppGatewayAdaptee
{
    public Task EnviarModelo(MensagemModeloWhatsApp mensagem)
    {
        var conteudo = $"{mensagem.NomeModelo}: {string.Join(" | ", mensagem.Parametros)}";
        caixaSaida.Registrar(new NotificacaoSimulada { Canal = "WhatsApp", Para = mensagem.Para, Conteudo = conteudo });
        logger.LogInformation("WhatsApp simulado para {Para}: {Conteudo}", mensagem.Para, conteudo);
        return Task.CompletedTask;
    }
}
