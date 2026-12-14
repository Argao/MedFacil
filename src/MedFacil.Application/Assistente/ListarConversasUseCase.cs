namespace MedFacil.Application.Assistente;

public sealed class ListarConversasUseCase(IConversaQuery conversas)
{
    public Task<IReadOnlyList<ConversaOutput>> Executar(FiltroConversas filtro) => conversas.Listar(filtro);
}
