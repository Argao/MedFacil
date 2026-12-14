using MedFacil.Domain.Common.Eventos;
using Microsoft.Extensions.DependencyInjection;

namespace MedFacil.Infrastructure.Persistence.Eventos;

public sealed class DomainEventDispatcher(IServiceProvider servicos) : IDomainEventDispatcher
{
    public async Task Despachar(IReadOnlyCollection<IDomainEvent> eventos)
    {
        foreach (var evento in eventos)
            await DespacharUm(evento);
    }

    private async Task DespacharUm(IDomainEvent evento)
    {
        var tipoHandler = typeof(IDomainEventObserver<>).MakeGenericType(evento.GetType());
        var tratar = tipoHandler.GetMethod(nameof(IDomainEventObserver<IDomainEvent>.Tratar))!;
        foreach (var handler in servicos.GetServices(tipoHandler))
            await (Task)tratar.Invoke(handler, [evento])!;
    }
}
