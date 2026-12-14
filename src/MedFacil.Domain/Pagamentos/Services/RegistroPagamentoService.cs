using MedFacil.Domain.Cobrancas;
using MedFacil.Domain.Common;

namespace MedFacil.Domain.Pagamentos.Services;

public sealed class RegistroPagamentoService(IPagamentoRepository pagamentos, TimeProvider relogio)
    : IRegistroPagamentoService
{
    public async Task<Pagamento> Registrar(Cobranca cobranca, PedidoPagamento pedido)
    {
        await GarantirQueAindaNaoFoiPaga(pedido.ConsultaId);
        var pagamento = Pagamento.Registrar(cobranca, Dados(pedido));
        await pagamentos.Adicionar(pagamento);
        return pagamento;
    }

    private async Task GarantirQueAindaNaoFoiPaga(Guid consultaId)
    {
        if (await pagamentos.ExisteParaConsulta(consultaId))
            throw new PagamentoJaRegistradoException(consultaId);
    }

    private DadosPagamento Dados(PedidoPagamento pedido) => new()
    {
        ConsultaId = pedido.ConsultaId,
        Forma = pedido.Forma,
        RegistradoEm = relogio.AgoraLocal(),
    };
}
