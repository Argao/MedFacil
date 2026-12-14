using MedFacil.Application.Convenios;
using MedFacil.Domain.Pacientes;

namespace MedFacil.Application.Pacientes;

public sealed record PacienteOutput
{
    public required Guid Id { get; init; }

    public required string Nome { get; init; }

    public required string Cpf { get; init; }

    public string? Telefone { get; init; }

    public string? Email { get; init; }

    public CarteirinhaOutput? Carteirinha { get; init; }

    public static PacienteOutput De(Paciente paciente) => new()
    {
        Id = paciente.Id,
        Nome = paciente.Nome,
        Cpf = paciente.Cpf.Numero,
        Telefone = paciente.Contato.Telefone,
        Email = paciente.Contato.Email,
        Carteirinha = paciente.Carteirinha is { } carteirinha ? CarteirinhaOutput.De(carteirinha) : null,
    };
}
