using Microsoft.AspNetCore.Mvc;

namespace MedFacil.API.Endpoints.Assistente;

public sealed record MensagemRequest([FromBody] MensagemBody Corpo, [FromServices] TimeProvider Relogio);
