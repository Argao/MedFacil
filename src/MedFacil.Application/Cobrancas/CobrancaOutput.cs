using MedFacil.Domain.Cobrancas;

namespace MedFacil.Application.Cobrancas;

public sealed record CobrancaOutput(decimal Valor, RegraCobranca Regra)
{
    public static CobrancaOutput De(Cobranca cobranca) => new(cobranca.Valor.Valor, cobranca.Regra);
}
