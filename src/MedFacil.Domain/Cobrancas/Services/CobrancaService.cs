using MedFacil.Domain.Consultas;

namespace MedFacil.Domain.Cobrancas.Services;

public sealed class CobrancaService(CalculadoraCobrancaContext calculadora, IConsultaRepository consultas)
    : ICobrancaService
{
    public async Task<Cobranca> CalcularPara(PedidoCobranca pedido)
    {
        var consulta = await consultas.ObterOuFalhar(pedido.ConsultaId);
        consulta.Situacao.GarantirQuePodeSerCobrada();
        return await calculadora.Calcular(new SolicitacaoCobranca(consulta, pedido.PorConvenio));
    }
}
