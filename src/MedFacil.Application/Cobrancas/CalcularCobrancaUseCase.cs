using MedFacil.Domain.Cobrancas.Services;

namespace MedFacil.Application.Cobrancas;

public sealed class CalcularCobrancaUseCase(ICobrancaService cobrancas)
{
    public async Task<CobrancaOutput> Executar(CobrancaInput input) =>
        CobrancaOutput.De(await cobrancas.CalcularPara(input.ParaPedido()));
}
