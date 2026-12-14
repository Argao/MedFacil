using MedFacil.Domain.Common.Eventos;

namespace MedFacil.Infrastructure.Persistence.Eventos;

public sealed class DespachanteNulo : IDomainEventDispatcher
{
    public Task Despachar(IReadOnlyCollection<IDomainEvent> eventos) => Task.CompletedTask;
}
