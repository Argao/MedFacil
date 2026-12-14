using MedFacil.Domain.Common;

namespace MedFacil.Domain.Pacientes;

public sealed class CpfInvalidoException(string cpf) : DomainException($"O CPF {cpf} não é válido.");
