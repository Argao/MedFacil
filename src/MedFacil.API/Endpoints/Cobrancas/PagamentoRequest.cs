using Microsoft.AspNetCore.Mvc;

namespace MedFacil.API.Endpoints.Cobrancas;

public sealed record PagamentoRequest([FromRoute] Guid Id, [FromBody] PagamentoBody Corpo);
