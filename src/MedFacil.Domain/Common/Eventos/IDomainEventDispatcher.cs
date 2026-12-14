namespace MedFacil.Domain.Common.Eventos;

public interface IDomainEventDispatcher
{
    Task Despachar(IReadOnlyCollection<IDomainEvent> eventos);
}
