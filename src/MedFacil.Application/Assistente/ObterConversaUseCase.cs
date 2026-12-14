using MedFacil.Domain.Common;

namespace MedFacil.Application.Assistente;

public sealed class ObterConversaUseCase(IConversaQuery conversas)
{
    public async Task<ConversaOutput> Executar(Guid conversaId) =>
        await conversas.Obter(conversaId) ?? throw new EntidadeNaoEncontradaException("Conversa", conversaId);
}
