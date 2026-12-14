namespace MedFacil.Domain.Common.Eventos;

public interface IDomainEventObserver<in TEvento>
    where TEvento : IDomainEvent
{
    Task Tratar(TEvento evento);
}
