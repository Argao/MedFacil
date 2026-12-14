namespace MedFacil.Infrastructure.Notificacoes.WhatsApp;

public sealed record MensagemModeloWhatsApp
{
    public required string Para { get; init; }

    public required string NomeModelo { get; init; }

    public required IReadOnlyList<string> Parametros { get; init; }
}
