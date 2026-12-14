using MedFacil.Domain.Common;

namespace MedFacil.Domain.Assistente;

public sealed class SemHorariosLivresException()
    : DomainException("Não há horários livres do médico nos próximos dias para oferecer.");
