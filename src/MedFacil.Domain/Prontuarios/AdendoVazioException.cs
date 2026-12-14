using MedFacil.Domain.Common;

namespace MedFacil.Domain.Prontuarios;

public sealed class AdendoVazioException() : DomainException("O texto do adendo é obrigatório.");
