using MedFacil.Application.Convenios;
using MedFacil.Domain.Pacientes;

namespace MedFacil.Application.Pacientes;

public sealed record PacienteInput
{
    public required string Nome { get; init; }

    public required string Cpf { get; init; }

    public string? Telefone { get; init; }

    public string? Email { get; init; }

    public CarteirinhaInput? Carteirinha { get; init; }

    public DadosPaciente ParaDados() => new()
    {
        Nome = Nome,
        Cpf = Domain.Pacientes.Cpf.Criar(Cpf),
        Contato = Contato.Criar(Telefone, Email),
        Carteirinha = Carteirinha?.ParaCarteirinha(),
    };
}
