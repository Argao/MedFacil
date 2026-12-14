using MedFacil.Domain.Assistente;

namespace MedFacil.Application.Assistente;

public sealed record AcaoOutput
{
    public required Guid Id { get; init; }

    public required string Tipo { get; init; }

    public Guid? ConsultaId { get; init; }

    public DateTime? InicioAnterior { get; init; }

    public DateTime? InicioNovo { get; init; }

    public required DateTime ExecutadaEm { get; init; }

    public DateTime? DesfeitaEm { get; init; }

    public static AcaoOutput De(AcaoAssistente acao) => new()
    {
        Id = acao.Id,
        Tipo = acao.Tipo.ToString(),
        ConsultaId = acao.ConsultaId,
        InicioAnterior = acao.InicioAnterior,
        InicioNovo = acao.InicioNovo,
        ExecutadaEm = acao.ExecutadaEm,
        DesfeitaEm = acao.DesfeitaEm,
    };
}
