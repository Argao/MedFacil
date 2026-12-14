using Microsoft.AspNetCore.Mvc;

namespace MedFacil.API.Endpoints.Consultas;

public sealed record AgendaRequest([FromRoute] Guid MedicoId, [FromQuery] DateOnly Data);
