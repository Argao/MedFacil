using MedFacil.Domain.Common.Eventos;

namespace MedFacil.Domain.Assistente.Eventos;

public sealed record AssistenteRespondeu(string Telefone, string Texto) : IDomainEvent;
