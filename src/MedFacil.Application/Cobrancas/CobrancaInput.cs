using MedFacil.Domain.Cobrancas;

namespace MedFacil.Application.Cobrancas;

public sealed record CobrancaInput(Guid ConsultaId, bool PorConvenio)
{
    public PedidoCobranca ParaPedido() => new(ConsultaId, PorConvenio);
}
