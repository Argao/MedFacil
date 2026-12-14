namespace MedFacil.Domain.Assistente.Comandos;

public sealed class AgendaCommandInvoker(IEnumerable<IAgendaCommand> comandos)
{
    private readonly IReadOnlyDictionary<TipoAcao, IAgendaCommand> _porTipo = comandos.ToDictionary(comando => comando.Tipo);

    public Task<AcaoAssistente> Executar(TipoAcao tipo, ExecucaoComando execucao) => _porTipo[tipo].Executar(execucao);

    public Task Desfazer(AcaoAssistente acao, DateTime agora) => ComandoQueDesfaz(acao.Tipo).Desfazer(acao, agora);

    private IAgendaCommand ComandoQueDesfaz(TipoAcao tipo) =>
        _porTipo.TryGetValue(tipo, out var comando)
            ? comando
            : throw new AcaoNaoPodeSerDesfeitaException($"A ação {tipo} fica registrada, mas não pode ser desfeita.");
}
