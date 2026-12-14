using MedFacil.Domain.Common.Eventos;
using MedFacil.Domain.Consultas.Eventos;

namespace MedFacil.Domain.Lembretes.Observers;

public sealed class CancelarLembreteAoCancelarConcreteObserver(ILembreteRepository lembretes) : IDomainEventObserver<ConsultaCancelada>
{
    public Task Tratar(ConsultaCancelada evento) => lembretes.CancelarPendenteDaConsulta(evento.ConsultaId);
}
