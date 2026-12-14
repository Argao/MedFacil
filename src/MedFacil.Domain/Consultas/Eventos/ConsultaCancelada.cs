using MedFacil.Domain.Common.Eventos;

namespace MedFacil.Domain.Consultas.Eventos;

public sealed record ConsultaCancelada(Guid ConsultaId) : IDomainEvent;
