using MedFacil.Domain.Common;

namespace MedFacil.Domain.Prontuarios;

public sealed class ExclusaoProntuarioNaoPermitidaException(DateTime liberadoEm)
    : DomainException($"O prontuário só pode ser excluído a partir de {liberadoEm:dd/MM/yyyy}, 20 anos depois do último registro.");
