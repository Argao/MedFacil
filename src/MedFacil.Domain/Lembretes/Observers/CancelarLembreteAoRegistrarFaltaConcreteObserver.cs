using MedFacil.Domain.Common.Eventos;
using MedFacil.Domain.Consultas.Eventos;

namespace MedFacil.Domain.Lembretes.Observers;

public sealed class CancelarLembreteAoRegistrarFaltaConcreteObserver(ILembreteRepository lembretes) : IDomainEventObserver<FaltaRegistrada>
{
    public Task Tratar(FaltaRegistrada evento) => lembretes.CancelarPendenteDaConsulta(evento.ConsultaId);
}
