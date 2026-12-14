using MedFacil.Domain.Cobrancas;
using MedFacil.Domain.Cobrancas.Estrategias;
using MedFacil.Domain.Common;

namespace MedFacil.Domain.Tests.Fakes;

public sealed class CobrancaStrategyFake(int prioridade, bool seAplica) : ICobrancaStrategy
{
    public int Prioridade => prioridade;

    public bool FoiConsultada { get; private set; }

    public Task<bool> SeAplicaA(SolicitacaoCobranca solicitacao)
    {
        FoiConsultada = true;
        return Task.FromResult(seAplica);
    }

    public Task<Cobranca> Calcular(SolicitacaoCobranca solicitacao) =>
        Task.FromResult(new Cobranca(Dinheiro.Criar(prioridade), RegraCobranca.Particular));
}
