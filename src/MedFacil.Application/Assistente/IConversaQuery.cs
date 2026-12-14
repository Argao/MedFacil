namespace MedFacil.Application.Assistente;

public interface IConversaQuery
{
    Task<IReadOnlyList<ConversaOutput>> Listar(FiltroConversas filtro);

    Task<ConversaOutput?> Obter(Guid id);
}
