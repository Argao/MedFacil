using MedFacil.Domain.Common;

namespace MedFacil.Domain.Pacientes;

public sealed class PacienteInvalidoException(string motivo) : DomainException(motivo);
