namespace MedFacil.Domain.Convenios;

public sealed record Carteirinha
{
    public Guid ConvenioId { get; }

    public string Numero { get; }

    private Carteirinha(Guid convenioId, string numero)
    {
        ConvenioId = convenioId;
        Numero = numero;
    }

    public static Carteirinha Criar(Guid convenioId, string numero)
    {
        if (string.IsNullOrWhiteSpace(numero))
            throw new ConvenioInvalidoException("O número da carteirinha é obrigatório.");
        return new Carteirinha(convenioId, numero.Trim());
    }
}
