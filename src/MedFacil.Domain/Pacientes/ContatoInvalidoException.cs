using MedFacil.Domain.Common;

namespace MedFacil.Domain.Pacientes;

public sealed class ContatoInvalidoException(string motivo) : DomainException(motivo);
