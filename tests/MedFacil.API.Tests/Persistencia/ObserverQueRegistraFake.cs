using MedFacil.Domain.Common.Eventos;
using MedFacil.Domain.Consultas.Eventos;

namespace MedFacil.API.Tests.Persistencia;

public sealed class ObserverQueRegistraFake(BancoEmMemoria banco) : IDomainEventObserver<ConsultaAgendada>
{
    private readonly List<(ConsultaAgendada Evento, bool ConsultaJaSalva)> _recebidos = [];

    public IReadOnlyList<(ConsultaAgendada Evento, bool ConsultaJaSalva)> Recebidos => _recebidos;

    public Task Tratar(ConsultaAgendada evento)
    {
        using var contexto = banco.NovoContexto();
        _recebidos.Add((evento, contexto.Consultas.Any(consulta => consulta.Id == evento.ConsultaId)));
        return Task.CompletedTask;
    }
}
