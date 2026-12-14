using MedFacil.Domain.Common;

namespace MedFacil.Domain.Medicos;

public sealed class MedicoInvalidoException(string motivo) : DomainException(motivo);
