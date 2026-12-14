using MedFacil.Application.Assistente;

namespace MedFacil.Application.Tests.Assistente;

public sealed class HistoricoFaltasQueryFake(bool temHistorico) : IHistoricoFaltasQuery
{
    public List<AlertaFaltasOutput> Alertas { get; } = [];

    public Task<bool> TemHistoricoDeFaltas(Guid pacienteId) => Task.FromResult(temHistorico);

    public Task<IReadOnlyList<AlertaFaltasOutput>> ListarAlertas() => Task.FromResult<IReadOnlyList<AlertaFaltasOutput>>(Alertas);
}
