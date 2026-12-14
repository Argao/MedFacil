using MedFacil.Domain.Common;

namespace MedFacil.Domain.Consultas;

public sealed class TransicaoSituacaoInvalidaException(string situacao, string acao)
    : DomainException($"Não é permitido {acao} na situação {situacao}.");
