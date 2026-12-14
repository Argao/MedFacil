using MedFacil.Domain.Common;
using MedFacil.Domain.Common.Eventos;
using MedFacil.Domain.Consultas.Eventos;

namespace MedFacil.Domain.Lembretes.Observers;

public sealed class ProgramarLembreteAoAgendarConcreteObserver(ILembreteRepository lembretes, TimeProvider relogio)
    : IDomainEventObserver<ConsultaAgendada>
{
    public Task Tratar(ConsultaAgendada evento) =>
        lembretes.Programar(new ProgramacaoLembrete
        {
            ConsultaId = evento.ConsultaId,
            InicioConsulta = evento.Inicio,
            Agora = relogio.AgoraLocal(),
        });
}
