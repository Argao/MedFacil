namespace MedFacil.Domain.Pagamentos;

public sealed record DadosPagamento
{
    public required Guid ConsultaId { get; init; }

    public required FormaPagamento Forma { get; init; }

    public required DateTime RegistradoEm { get; init; }
}
