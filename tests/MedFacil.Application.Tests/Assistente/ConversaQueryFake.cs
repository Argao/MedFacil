using MedFacil.Application.Assistente;
using MedFacil.Domain.Assistente;

namespace MedFacil.Application.Tests.Assistente;

public sealed class ConversaQueryFake(params ConversaAgendamento[] conversas) : IConversaQuery
{
    public Task<IReadOnlyList<ConversaOutput>> Listar(FiltroConversas filtro)
    {
        var filtradas = conversas.Where(conversa => filtro.Etapa is null || conversa.Etapa.Nome == filtro.Etapa);
        return Task.FromResult<IReadOnlyList<ConversaOutput>>(filtradas.Select(ConversaOutput.De).ToList());
    }

    public Task<ConversaOutput?> Obter(Guid id) =>
        Task.FromResult(conversas.Where(conversa => conversa.Id == id).Select(ConversaOutput.De).FirstOrDefault());
}
