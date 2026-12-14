using MedFacil.Domain.Common;

namespace MedFacil.Domain.Pagamentos;

public sealed class PagamentoJaRegistradoException(Guid consultaId)
    : DomainException($"A consulta {consultaId} já tem pagamento registrado.");
