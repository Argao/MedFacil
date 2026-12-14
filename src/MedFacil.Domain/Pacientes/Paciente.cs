using MedFacil.Domain.Convenios;

namespace MedFacil.Domain.Pacientes;

public sealed class Paciente
{
    public Guid Id { get; private set; }

    public string Nome { get; private set; } = string.Empty;

    public Cpf Cpf { get; private set; } = null!;

    public Contato Contato { get; private set; } = null!;

    public Carteirinha? Carteirinha { get; private set; }

    private Paciente()
    {
    }

    public static Paciente Cadastrar(DadosPaciente dados)
    {
        var paciente = new Paciente { Id = Guid.NewGuid() };
        paciente.Atualizar(dados);
        return paciente;
    }

    public void Atualizar(DadosPaciente dados)
    {
        if (string.IsNullOrWhiteSpace(dados.Nome))
            throw new PacienteInvalidoException("O nome do paciente é obrigatório.");
        Nome = dados.Nome.Trim();
        Cpf = dados.Cpf;
        Contato = dados.Contato;
        Carteirinha = dados.Carteirinha;
    }

    public Carteirinha CarteirinhaParaConvenio() =>
        Carteirinha ?? throw new ConvenioInvalidoException($"O paciente {Nome} não tem carteirinha de convênio.");
}
