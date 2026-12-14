using Microsoft.AspNetCore.Mvc;

namespace MedFacil.API.Endpoints.Cobrancas;

public sealed record CobrancaRequest([FromRoute] Guid Id, [FromQuery] bool PorConvenio);
