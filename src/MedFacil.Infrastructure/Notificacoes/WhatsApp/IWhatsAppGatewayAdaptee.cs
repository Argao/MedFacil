namespace MedFacil.Infrastructure.Notificacoes.WhatsApp;

public interface IWhatsAppGatewayAdaptee
{
    Task EnviarModelo(MensagemModeloWhatsApp mensagem);
}
