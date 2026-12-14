namespace MedFacil.Domain.Common;

public sealed record Dinheiro
{
    public static readonly Dinheiro Zero = new(0m);

    public decimal Valor { get; }

    public bool EhZero => Valor == 0m;

    private Dinheiro(decimal valor) => Valor = valor;

    public static Dinheiro Criar(decimal valor)
    {
        if (valor < 0m)
            throw new ValorNegativoException(valor);
        return new Dinheiro(Math.Round(valor, 2, MidpointRounding.AwayFromZero));
    }

    public override string ToString() => $"R$ {Valor:N2}";
}
