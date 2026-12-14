using MedFacil.Domain.Assistente;
using MedFacil.Domain.Assistente.Etapas;
using MedFacil.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace MedFacil.Infrastructure.Repositories;

public sealed class ConversaAgendamentoRepository(MedFacilDbContext contexto) : IConversaAgendamentoRepository
{
    public Task<ConversaAgendamento?> ObterPorId(Guid id) =>
        contexto.Conversas.FirstOrDefaultAsync(conversa => conversa.Id == id);

    public Task<ConversaAgendamento?> ObterEmAndamentoDoTelefone(string telefone)
    {
        var encerrada = EtapasConversa.Encerrada;
        return contexto.Conversas
            .Where(conversa => conversa.Telefone == telefone && conversa.Etapa != encerrada)
            .OrderByDescending(conversa => conversa.AbertaEm)
            .FirstOrDefaultAsync();
    }

    public async Task Adicionar(ConversaAgendamento conversa)
    {
        contexto.Conversas.Add(conversa);
        await contexto.SaveChangesAsync();
    }

    public Task Atualizar(ConversaAgendamento conversa) => contexto.SaveChangesAsync();
}
