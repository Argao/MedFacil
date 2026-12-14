using MedFacil.Domain.Common;

namespace MedFacil.Domain.Cobrancas;

public sealed record Cobranca(Dinheiro Valor, RegraCobranca Regra)
{
    public bool EhIsenta => Valor.EhZero;
}
