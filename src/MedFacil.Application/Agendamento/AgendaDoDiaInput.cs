namespace MedFacil.Application.Agendamento;

public sealed record AgendaDoDiaInput(Guid MedicoId, DateOnly Data);
