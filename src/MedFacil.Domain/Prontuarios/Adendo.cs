namespace MedFacil.Domain.Prontuarios;

public sealed record Adendo
{
    public string Texto { get; private init; } = string.Empty;

    public Guid MedicoId { get; private init; }

    public DateTime Em { get; private init; }

    private Adendo()
    {
    }

    internal static Adendo Criar(NovoAdendo novo)
    {
        if (string.IsNullOrWhiteSpace(novo.Texto))
            throw new AdendoVazioException();
        return new Adendo { Texto = novo.Texto.Trim(), MedicoId = novo.Operacao.MedicoId, Em = novo.Operacao.Em };
    }
}
