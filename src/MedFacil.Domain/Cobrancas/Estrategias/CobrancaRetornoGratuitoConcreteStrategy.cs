using MedFacil.Domain.Common;
using MedFacil.Domain.Consultas;

namespace MedFacil.Domain.Cobrancas.Estrategias;

public sealed class CobrancaRetornoGratuitoConcreteStrategy(IConsultaRepository consultas) : ICobrancaStrategy
{
    private const int PrazoRetornoGratuitoEmDias = 30;

    public int Prioridade => 1;

    public async Task<bool> SeAplicaA(SolicitacaoCobranca solicitacao)
    {
        var origem = await ConsultaDeOrigem(solicitacao.Consulta);
        return origem is not null && DiasEntre(origem, solicitacao.Consulta) <= PrazoRetornoGratuitoEmDias;
    }

    public Task<Cobranca> Calcular(SolicitacaoCobranca solicitacao) =>
        Task.FromResult(new Cobranca(Dinheiro.Zero, RegraCobranca.RetornoGratuito));

    private Task<Consulta?> ConsultaDeOrigem(Consulta consulta) =>
        consulta.ConsultaOrigemId is { } origemId ? consultas.ObterPorId(origemId) : Task.FromResult<Consulta?>(null);

    private static int DiasEntre(Consulta origem, Consulta retorno) =>
        retorno.Periodo.Dia.DayNumber - origem.Periodo.Dia.DayNumber;
}
