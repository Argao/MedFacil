using MedFacil.Domain.Common;

namespace MedFacil.Domain.Assistente;

public sealed class AcaoNaoPodeSerDesfeitaException(string motivo) : DomainException(motivo);
