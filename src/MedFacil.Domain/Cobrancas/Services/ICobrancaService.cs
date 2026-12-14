namespace MedFacil.Domain.Cobrancas.Services;

public interface ICobrancaService
{
    Task<Cobranca> CalcularPara(PedidoCobranca pedido);
}
