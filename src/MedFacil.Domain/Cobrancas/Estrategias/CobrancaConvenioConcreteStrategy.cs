using MedFacil.Domain.Common;
using MedFacil.Domain.Convenios;
using MedFacil.Domain.Pacientes;

namespace MedFacil.Domain.Cobrancas.Estrategias;

public sealed class CobrancaConvenioConcreteStrategy(IPacienteRepository pacientes, IConvenioRepository convenios) : ICobrancaStrategy
{
    public int Prioridade => 2;

    public Task<bool> SeAplicaA(SolicitacaoCobranca solicitacao) => Task.FromResult(solicitacao.PorConvenio);

    public async Task<Cobranca> Calcular(SolicitacaoCobranca solicitacao)
    {
        var carteirinha = (await PacienteDa(solicitacao)).CarteirinhaParaConvenio();
        var convenio = await ConvenioDa(carteirinha);
        convenio.GarantirQueEstaAtivo();
        return new Cobranca(convenio.ValorConsulta, RegraCobranca.Convenio);
    }

    private async Task<Paciente> PacienteDa(SolicitacaoCobranca solicitacao)
    {
        var pacienteId = solicitacao.Consulta.PacienteId;
        return await pacientes.ObterPorId(pacienteId) ?? throw new EntidadeNaoEncontradaException("Paciente", pacienteId);
    }

    private async Task<Convenio> ConvenioDa(Carteirinha carteirinha) =>
        await convenios.ObterPorId(carteirinha.ConvenioId)
        ?? throw new ConvenioInvalidoException("O convênio da carteirinha não está cadastrado.");
}
