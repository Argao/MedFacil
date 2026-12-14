using MedFacil.Domain.Common;

namespace MedFacil.Domain.Pacientes;

public sealed class CpfJaCadastradoException(Cpf cpf) : DomainException($"Já existe um paciente com o CPF {cpf}.");
