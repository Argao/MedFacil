using MedFacil.Domain.Common;

namespace MedFacil.Domain.Prontuarios;

public sealed class AtendimentoNaoPermitidoException(string situacao)
    : DomainException($"A consulta está {situacao} e precisa estar Realizada para ter atendimento.");
