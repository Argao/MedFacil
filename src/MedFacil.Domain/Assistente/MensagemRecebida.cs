namespace MedFacil.Domain.Assistente;

public sealed record MensagemRecebida
{
    public required string Telefone { get; init; }

    public required string Texto { get; init; }

    public required DateTime RecebidaEm { get; init; }
}
