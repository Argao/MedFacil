using MedFacil.Domain.Assistente.Comandos;
using MedFacil.Domain.Assistente.IA;

namespace MedFacil.Domain.Assistente.Tratamentos;

public sealed record AtendimentoMensagem
{
    public required ConversaAgendamento Conversa { get; init; }

    public required InterpretacaoMensagem Interpretacao { get; init; }

    public required DateTime Agora { get; init; }

    public ExecucaoComando ExecucaoSobreAConsulta() => new(Conversa.ConsultaId!.Value, Agora);
}
