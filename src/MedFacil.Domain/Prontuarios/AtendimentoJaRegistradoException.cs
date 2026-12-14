using MedFacil.Domain.Common;

namespace MedFacil.Domain.Prontuarios;

public sealed class AtendimentoJaRegistradoException(Guid consultaId)
    : DomainException($"A consulta {consultaId} já tem um atendimento registrado.");
