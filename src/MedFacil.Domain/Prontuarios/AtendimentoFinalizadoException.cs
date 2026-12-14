using MedFacil.Domain.Common;

namespace MedFacil.Domain.Prontuarios;

public sealed class AtendimentoFinalizadoException(string acao)
    : DomainException($"O atendimento está finalizado e não pode ser {acao}; registre um adendo.");
