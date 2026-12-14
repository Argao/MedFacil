using MedFacil.Infrastructure.Notificacoes.WhatsApp;

namespace MedFacil.API.Tests.Notificacoes;

public sealed class WhatsAppGatewayFake : IWhatsAppGatewayAdaptee
{
    public List<MensagemModeloWhatsApp> Enviadas { get; } = [];

    public Task EnviarModelo(MensagemModeloWhatsApp mensagem)
    {
        Enviadas.Add(mensagem);
        return Task.CompletedTask;
    }
}
