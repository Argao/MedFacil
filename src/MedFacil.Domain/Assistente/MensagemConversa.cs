namespace MedFacil.Domain.Assistente;

public sealed record MensagemConversa
{
    public required AutorMensagem Autor { get; init; }

    public required string Texto { get; init; }

    public required DateTime Em { get; init; }
}
