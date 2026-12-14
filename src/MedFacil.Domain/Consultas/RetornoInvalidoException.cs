using MedFacil.Domain.Common;

namespace MedFacil.Domain.Consultas;

public sealed class RetornoInvalidoException(string motivo) : DomainException(motivo);
