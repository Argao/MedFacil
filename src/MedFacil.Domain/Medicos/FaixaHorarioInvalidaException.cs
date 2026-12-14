using MedFacil.Domain.Common;

namespace MedFacil.Domain.Medicos;

public sealed class FaixaHorarioInvalidaException(TimeOnly inicio, TimeOnly fim)
    : DomainException($"O horário de atendimento das {inicio:HH:mm} às {fim:HH:mm} precisa terminar depois de começar.");
