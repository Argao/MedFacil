using MedFacil.Domain.Common;

namespace MedFacil.Domain.Assistente;

public sealed class TransicaoEtapaInvalidaException(string etapa, string acao)
    : DomainException($"Não é permitido {acao} uma conversa na etapa {etapa}.");
