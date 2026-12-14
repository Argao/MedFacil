namespace MedFacil.Domain.Common;

public sealed class ValorNegativoException(decimal valor) : DomainException($"O valor {valor:N2} não pode ser negativo.");
