using MedFacil.Domain.Common;

namespace MedFacil.Domain.Convenios;

public sealed class ConvenioInvalidoException(string motivo) : DomainException(motivo);
