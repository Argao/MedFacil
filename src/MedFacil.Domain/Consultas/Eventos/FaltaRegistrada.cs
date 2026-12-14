using MedFacil.Domain.Common.Eventos;

namespace MedFacil.Domain.Consultas.Eventos;

public sealed record FaltaRegistrada(Guid ConsultaId, Guid PacienteId) : IDomainEvent;
