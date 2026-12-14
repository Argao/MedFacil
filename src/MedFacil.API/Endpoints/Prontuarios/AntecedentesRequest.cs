using MedFacil.Application.Prontuarios;
using Microsoft.AspNetCore.Mvc;

namespace MedFacil.API.Endpoints.Prontuarios;

public sealed record AntecedentesRequest([FromRoute] Guid Id, [FromBody] AntecedentesInput Corpo);
