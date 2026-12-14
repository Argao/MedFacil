namespace MedFacil.Domain.Common;

public sealed class EntidadeNaoEncontradaException(string entidade, Guid id)
    : DomainException($"{entidade} com id {id} não existe.");
