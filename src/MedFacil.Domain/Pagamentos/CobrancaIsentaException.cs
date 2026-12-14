using MedFacil.Domain.Common;

namespace MedFacil.Domain.Pagamentos;

public sealed class CobrancaIsentaException()
    : DomainException("A consulta não tem valor a pagar e não recebe registro de pagamento.");
