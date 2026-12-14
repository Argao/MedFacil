using MedFacil.Domain.Cobrancas.Estrategias;

namespace MedFacil.Domain.Cobrancas.Services;

public sealed class CalculadoraCobrancaContext(IEnumerable<ICobrancaStrategy> estrategias)
{
    private readonly IReadOnlyList<ICobrancaStrategy> _estrategias =
        estrategias.OrderBy(estrategia => estrategia.Prioridade).ToList();

    public async Task<Cobranca> Calcular(SolicitacaoCobranca solicitacao)
    {
        var estrategia = await PrimeiraQueSeAplicaA(solicitacao);
        return await estrategia.Calcular(solicitacao);
    }

    private async Task<ICobrancaStrategy> PrimeiraQueSeAplicaA(SolicitacaoCobranca solicitacao) =>
        await _estrategias.ToAsyncEnumerable()
            .FirstAsync((estrategia, _) => new ValueTask<bool>(estrategia.SeAplicaA(solicitacao)));
}
