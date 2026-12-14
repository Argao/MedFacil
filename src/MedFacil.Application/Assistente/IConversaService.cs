using MedFacil.Domain.Assistente;

namespace MedFacil.Application.Assistente;

public interface IConversaService
{
    Task<ConversaAgendamento> ObterOuAbrir(MensagemRecebida mensagem);

    Task Salvar(ConversaAgendamento conversa);
}
