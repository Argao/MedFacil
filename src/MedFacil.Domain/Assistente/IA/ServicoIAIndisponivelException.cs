using MedFacil.Domain.Common;

namespace MedFacil.Domain.Assistente.IA;

public sealed class ServicoIAIndisponivelException(string motivo)
    : DomainException($"O serviço de IA não respondeu: {motivo}");
