using MedFacil.Infrastructure.Notificacoes.Email;
using Microsoft.Extensions.Logging;

namespace MedFacil.Infrastructure.Notificacoes.Simulacao;

public sealed class EmailGatewaySimulado(CaixaSaidaSimulada caixaSaida, ILogger<EmailGatewaySimulado> logger) : IEmailGatewayAdaptee
{
    public Task Enviar(MensagemEmail mensagem)
    {
        var conteudo = $"{mensagem.Assunto}: {mensagem.CorpoHtml}";
        caixaSaida.Registrar(new NotificacaoSimulada { Canal = "Email", Para = mensagem.Para, Conteudo = conteudo });
        logger.LogInformation("E-mail simulado para {Para}: {Conteudo}", mensagem.Para, conteudo);
        return Task.CompletedTask;
    }
}
