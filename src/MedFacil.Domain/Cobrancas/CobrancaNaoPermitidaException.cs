using MedFacil.Domain.Common;

namespace MedFacil.Domain.Cobrancas;

public sealed class CobrancaNaoPermitidaException(string situacao)
    : DomainException($"A consulta está {situacao} e só pode ser cobrada depois de Realizada.");
