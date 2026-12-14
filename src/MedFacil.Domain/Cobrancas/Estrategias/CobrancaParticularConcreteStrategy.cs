using MedFacil.Domain.Common;
using MedFacil.Domain.Medicos;

namespace MedFacil.Domain.Cobrancas.Estrategias;

public sealed class CobrancaParticularConcreteStrategy(IMedicoRepository medicos) : ICobrancaStrategy
{
    public int Prioridade => 3;

    public Task<bool> SeAplicaA(SolicitacaoCobranca solicitacao) => Task.FromResult(true);

    public async Task<Cobranca> Calcular(SolicitacaoCobranca solicitacao)
    {
        var medicoId = solicitacao.Consulta.MedicoId;
        var medico = await medicos.ObterPorId(medicoId) ?? throw new EntidadeNaoEncontradaException("Médico", medicoId);
        return new Cobranca(medico.ValorConsulta, RegraCobranca.Particular);
    }
}
