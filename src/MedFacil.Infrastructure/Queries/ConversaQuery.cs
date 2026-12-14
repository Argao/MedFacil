using MedFacil.Application.Assistente;
using MedFacil.Domain.Assistente;
using MedFacil.Domain.Assistente.Etapas;
using MedFacil.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace MedFacil.Infrastructure.Queries;

public sealed class ConversaQuery(MedFacilDbContext contexto) : IConversaQuery
{
    public async Task<IReadOnlyList<ConversaOutput>> Listar(FiltroConversas filtro)
    {
        var conversas = await DaEtapa(filtro.Etapa).OrderByDescending(conversa => conversa.AbertaEm).ToListAsync();
        return conversas.Select(ConversaOutput.De).ToList();
    }

    public async Task<ConversaOutput?> Obter(Guid id)
    {
        var conversa = await contexto.Conversas.AsNoTracking().FirstOrDefaultAsync(item => item.Id == id);
        return conversa is null ? null : ConversaOutput.De(conversa);
    }

    private IQueryable<ConversaAgendamento> DaEtapa(string? nomeEtapa)
    {
        var conversas = contexto.Conversas.AsNoTracking();
        if (nomeEtapa is null)
            return conversas;

        var etapa = EtapasConversa.DoNome(nomeEtapa);
        return conversas.Where(conversa => conversa.Etapa == etapa);
    }
}
