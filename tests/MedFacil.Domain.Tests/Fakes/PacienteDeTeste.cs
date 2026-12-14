using MedFacil.Domain.Convenios;
using MedFacil.Domain.Pacientes;

namespace MedFacil.Domain.Tests.Fakes;

public static class PacienteDeTeste
{
    public const string CpfPadrao = "52998224725";

    public static DadosPaciente Dados(string nome) => new()
    {
        Nome = nome,
        Cpf = Cpf.Criar(CpfPadrao),
        Contato = Contato.Criar("11987654321", email: null),
        Carteirinha = null,
    };

    public static Paciente Chamado(string nome) => Paciente.Cadastrar(Dados(nome));

    public static DadosPaciente Dados(this Paciente paciente) => new()
    {
        Nome = paciente.Nome,
        Cpf = paciente.Cpf,
        Contato = paciente.Contato,
        Carteirinha = paciente.Carteirinha,
    };

    public static Paciente ComCarteirinha(this Paciente paciente, Carteirinha carteirinha)
    {
        paciente.Atualizar(paciente.Dados() with { Carteirinha = carteirinha });
        return paciente;
    }
}
