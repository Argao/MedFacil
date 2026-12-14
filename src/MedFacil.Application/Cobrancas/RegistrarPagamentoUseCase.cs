using MedFacil.Domain.Cobrancas.Services;
using MedFacil.Domain.Pagamentos.Services;

namespace MedFacil.Application.Cobrancas;

public sealed class RegistrarPagamentoUseCase(ICobrancaService cobrancas, IRegistroPagamentoService registro)
{
    public async Task<PagamentoOutput> Executar(RegistrarPagamentoInput input)
    {
        var cobranca = await cobrancas.CalcularPara(input.ParaCobranca());
        var pagamento = await registro.Registrar(cobranca, input.ParaPagamento());
        return PagamentoOutput.De(pagamento);
    }
}
