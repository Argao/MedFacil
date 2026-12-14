using MedFacil.Domain.Convenios;

namespace MedFacil.Domain.Pacientes;

public sealed record DadosPaciente
{
    public required string Nome { get; init; }

    public required Cpf Cpf { get; init; }

    public required Contato Contato { get; init; }

    public Carteirinha? Carteirinha { get; init; }
}
