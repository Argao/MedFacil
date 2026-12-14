using Microsoft.AspNetCore.Mvc;

namespace MedFacil.API.Endpoints.Assistente;

public sealed record DesfazerAcaoRequest([FromRoute] Guid Id, [FromRoute] Guid AcaoId);
