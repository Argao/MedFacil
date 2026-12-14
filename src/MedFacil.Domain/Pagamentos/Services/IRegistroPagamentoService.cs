using MedFacil.Domain.Cobrancas;

namespace MedFacil.Domain.Pagamentos.Services;

public interface IRegistroPagamentoService
{
    Task<Pagamento> Registrar(Cobranca cobranca, PedidoPagamento pedido);
}
