using MedFacil.Domain.Common;
using MedFacil.Domain.Common.Eventos;
using MedFacil.Domain.Consultas.Eventos;

namespace MedFacil.Domain.Lembretes.Observers;

public sealed class ReprogramarLembreteAoRemarcarConcreteObserver(ILembreteRepository lembretes, TimeProvider relogio)
    : IDomainEventObserver<ConsultaRemarcada>
{
    public async Task Tratar(ConsultaRemarcada evento)
    {
        await lembretes.CancelarPendenteDaConsulta(evento.ConsultaId);
        await lembretes.Programar(new ProgramacaoLembrete
        {
            ConsultaId = evento.ConsultaId,
            InicioConsulta = evento.NovoInicio,
            Agora = relogio.AgoraLocal(),
        });
    }
}
