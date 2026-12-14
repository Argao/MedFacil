using MedFacil.Domain.Cobrancas;
using MedFacil.Domain.Pagamentos;

namespace MedFacil.Application.Cobrancas;

public sealed record RegistrarPagamentoInput(Guid ConsultaId, FormaPagamento Forma)
{
    public PedidoCobranca ParaCobranca() => new(ConsultaId, PorConvenio: Forma == FormaPagamento.Convenio);

    public PedidoPagamento ParaPagamento() => new(ConsultaId, Forma);
}
