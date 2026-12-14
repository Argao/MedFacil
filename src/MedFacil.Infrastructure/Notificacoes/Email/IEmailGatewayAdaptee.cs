namespace MedFacil.Infrastructure.Notificacoes.Email;

public interface IEmailGatewayAdaptee
{
    Task Enviar(MensagemEmail mensagem);
}
