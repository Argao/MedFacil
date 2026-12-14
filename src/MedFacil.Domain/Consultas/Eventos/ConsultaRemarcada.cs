using MedFacil.Domain.Common.Eventos;

namespace MedFacil.Domain.Consultas.Eventos;

public sealed record ConsultaRemarcada(Guid ConsultaId, DateTime NovoInicio) : IDomainEvent;
