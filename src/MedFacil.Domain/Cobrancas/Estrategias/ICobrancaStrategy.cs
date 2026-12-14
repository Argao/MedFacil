namespace MedFacil.Domain.Cobrancas.Estrategias;

public interface ICobrancaStrategy
{
    int Prioridade { get; }

    Task<bool> SeAplicaA(SolicitacaoCobranca solicitacao);

    Task<Cobranca> Calcular(SolicitacaoCobranca solicitacao);
}
