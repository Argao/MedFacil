namespace MedFacil.Domain.Assistente.Comandos;

public interface IAgendaCommand
{
    TipoAcao Tipo { get; }

    Task<AcaoAssistente> Executar(ExecucaoComando execucao);

    Task Desfazer(AcaoAssistente acao, DateTime agora);
}
