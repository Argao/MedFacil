namespace MedFacil.Infrastructure.Notificacoes.Simulacao;

public sealed record NotificacaoSimulada
{
    public required string Canal { get; init; }

    public required string Para { get; init; }

    public required string Conteudo { get; init; }
}
