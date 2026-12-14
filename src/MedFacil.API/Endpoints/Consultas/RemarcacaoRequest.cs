using Microsoft.AspNetCore.Mvc;

namespace MedFacil.API.Endpoints.Consultas;

public sealed record RemarcacaoRequest([FromRoute] Guid Id, [FromBody] RemarcacaoBody Corpo);
