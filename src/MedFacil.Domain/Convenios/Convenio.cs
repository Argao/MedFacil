using MedFacil.Domain.Common;

namespace MedFacil.Domain.Convenios;

public sealed class Convenio
{
    public Guid Id { get; private set; }

    public string Nome { get; private set; } = string.Empty;

    public Dinheiro ValorConsulta { get; private set; } = Dinheiro.Zero;

    public bool Ativo { get; private set; }

    private Convenio()
    {
    }

    public static Convenio Cadastrar(string nome, Dinheiro valorConsulta)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ConvenioInvalidoException("O nome do convênio é obrigatório.");
        return new Convenio { Id = Guid.NewGuid(), Nome = nome.Trim(), ValorConsulta = valorConsulta, Ativo = true };
    }

    public void Desativar() => Ativo = false;

    public void GarantirQueEstaAtivo()
    {
        if (!Ativo)
            throw new ConvenioInvalidoException($"O convênio {Nome} não está ativo.");
    }
}
