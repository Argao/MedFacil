using MedFacil.Domain.Common.Eventos;

namespace MedFacil.Domain.Consultas.Eventos;

public sealed record ConsultaAgendada(Guid ConsultaId, DateTime Inicio) : IDomainEvent;
