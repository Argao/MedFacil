namespace MedFacil.Infrastructure.Notificacoes.Email;

public sealed record MensagemEmail
{
    public required string Para { get; init; }

    public required string Assunto { get; init; }

    public required string CorpoHtml { get; init; }
}
