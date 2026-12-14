using Microsoft.AspNetCore.Mvc;

namespace MedFacil.API.Endpoints.Prontuarios;

public sealed record AdendoRequest([FromRoute] Guid Id, [FromBody] AdendoBody Corpo);
