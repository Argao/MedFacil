using MedFacil.Domain.Assistente;

namespace MedFacil.Application.Assistente;

public interface IAberturaConversaService
{
    Task<ConversaAgendamento> Abrir(MensagemRecebida mensagem);
}
