namespace MedFacil.Application.Assistente;

public sealed record MensagemOutput(string Autor, string Texto)
{
    public required DateTime Em { get; init; }
}
