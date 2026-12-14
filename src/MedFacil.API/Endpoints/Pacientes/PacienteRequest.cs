using MedFacil.Application.Pacientes;
using Microsoft.AspNetCore.Mvc;

namespace MedFacil.API.Endpoints.Pacientes;

public sealed record PacienteRequest([FromRoute] Guid Id, [FromBody] PacienteInput Corpo);
