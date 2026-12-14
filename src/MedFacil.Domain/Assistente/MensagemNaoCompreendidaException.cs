using MedFacil.Domain.Common;

namespace MedFacil.Domain.Assistente;

public sealed class MensagemNaoCompreendidaException()
    : DomainException("A mensagem é ambígua ou trata de outro assunto.");
