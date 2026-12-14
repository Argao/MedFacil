using MedFacil.Application.Prontuarios;
using Microsoft.AspNetCore.Mvc;

namespace MedFacil.API.Endpoints.Prontuarios;

public sealed record AtendimentoRequest([FromRoute] Guid Id, [FromBody] DadosClinicosInput Corpo);
