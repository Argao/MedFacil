namespace MedFacil.Domain.Pagamentos;

public sealed record PedidoPagamento(Guid ConsultaId, FormaPagamento Forma);
