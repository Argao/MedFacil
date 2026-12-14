using MedFacil.Domain.Common;

namespace MedFacil.Domain.Assistente;

public sealed class AcaoJaDesfeitaException(Guid acaoId) : DomainException($"A ação {acaoId} já foi desfeita.");
