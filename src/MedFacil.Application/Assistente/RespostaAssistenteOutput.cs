using MedFacil.Domain.Assistente;

namespace MedFacil.Application.Assistente;

public sealed record RespostaAssistenteOutput
{
    public required Guid ConversaId { get; init; }

    public required string Etapa { get; init; }

    public string? Resposta { get; init; }

    public required bool Encaminhada { get; init; }

    public string? MotivoEncaminhamento { get; init; }

    public required bool PacienteComHistoricoDeFaltas { get; init; }

    public static RespostaAssistenteOutput De(ConversaAgendamento conversa) => new()
    {
        ConversaId = conversa.Id,
        Etapa = conversa.Etapa.Nome,
        Resposta = UltimaRespostaDaAssistente(conversa),
        Encaminhada = conversa.MotivoEncaminhamento is not null,
        MotivoEncaminhamento = conversa.MotivoEncaminhamento,
        PacienteComHistoricoDeFaltas = conversa.PacienteComHistoricoDeFaltas,
    };

    private static string? UltimaRespostaDaAssistente(ConversaAgendamento conversa)
    {
        var ultima = conversa.Mensagens.LastOrDefault();
        return ultima?.Autor == AutorMensagem.Assistente ? ultima.Texto : null;
    }
}
