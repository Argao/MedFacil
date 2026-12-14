using MedFacil.Application.Medicos;
using Microsoft.AspNetCore.Mvc;

namespace MedFacil.API.Endpoints.Medicos;

public sealed record MedicoRequest([FromRoute] Guid Id, [FromBody] MedicoInput Corpo);
