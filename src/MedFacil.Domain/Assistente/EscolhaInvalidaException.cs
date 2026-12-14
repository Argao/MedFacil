using MedFacil.Domain.Common;

namespace MedFacil.Domain.Assistente;

public sealed class EscolhaInvalidaException(int? numero)
    : DomainException($"A escolha {numero?.ToString() ?? "(nenhuma)"} não corresponde a um dos horários oferecidos.");
