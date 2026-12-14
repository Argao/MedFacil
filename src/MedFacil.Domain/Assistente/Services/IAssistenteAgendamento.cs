namespace MedFacil.Domain.Assistente.Services;

public interface IAssistenteAgendamento
{
    Task Atender(ConversaAgendamento conversa, MensagemRecebida mensagem);
}
