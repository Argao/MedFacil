using MedFacil.Domain.Pagamentos;

namespace MedFacil.Application.Cobrancas;

public sealed record PagamentoOutput
{
    public required Guid Id { get; init; }

    public required Guid ConsultaId { get; init; }

    public required decimal Valor { get; init; }

    public required FormaPagamento Forma { get; init; }

    public required SituacaoPagamento Situacao { get; init; }

    public required DateTime RegistradoEm { get; init; }

    public static PagamentoOutput De(Pagamento pagamento) => new()
    {
        Id = pagamento.Id,
        ConsultaId = pagamento.ConsultaId,
        Valor = pagamento.Valor.Valor,
        Forma = pagamento.Forma,
        Situacao = pagamento.Situacao,
        RegistradoEm = pagamento.RegistradoEm,
    };
}
