using MedFacil.Domain.Assistente;
using MedFacil.Domain.Assistente.Etapas;

namespace MedFacil.Domain.Tests.Fakes;

public sealed class ConversaAgendamentoRepositoryFake : IConversaAgendamentoRepository
{
    private readonly List<ConversaAgendamento> _conversas = [];

    public IReadOnlyList<ConversaAgendamento> Conversas => _conversas;

    public int Atualizacoes { get; private set; }

    public ConversaAgendamentoRepositoryFake Com(ConversaAgendamento conversa)
    {
        _conversas.Add(conversa);
        return this;
    }

    public Task<ConversaAgendamento?> ObterPorId(Guid id) => Task.FromResult(_conversas.Find(conversa => conversa.Id == id));

    public Task<ConversaAgendamento?> ObterEmAndamentoDoTelefone(string telefone) =>
        Task.FromResult(_conversas.FindLast(conversa => conversa.Telefone == telefone && conversa.Etapa != EtapasConversa.Encerrada));

    public Task Adicionar(ConversaAgendamento conversa)
    {
        _conversas.Add(conversa);
        return Task.CompletedTask;
    }

    public Task Atualizar(ConversaAgendamento conversa)
    {
        Atualizacoes++;
        return Task.CompletedTask;
    }
}
