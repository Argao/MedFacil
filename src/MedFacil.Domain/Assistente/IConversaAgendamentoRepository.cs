namespace MedFacil.Domain.Assistente;

public interface IConversaAgendamentoRepository
{
    Task<ConversaAgendamento?> ObterPorId(Guid id);

    Task<ConversaAgendamento?> ObterEmAndamentoDoTelefone(string telefone);

    Task Adicionar(ConversaAgendamento conversa);

    Task Atualizar(ConversaAgendamento conversa);
}
