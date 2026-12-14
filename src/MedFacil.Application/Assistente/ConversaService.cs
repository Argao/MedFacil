using MedFacil.Domain.Assistente;

namespace MedFacil.Application.Assistente;

public sealed class ConversaService(IConversaAgendamentoRepository conversas, IAberturaConversaService abertura)
    : IConversaService
{
    public async Task<ConversaAgendamento> ObterOuAbrir(MensagemRecebida mensagem) =>
        await conversas.ObterEmAndamentoDoTelefone(mensagem.Telefone) ?? await AbrirNova(mensagem);

    public Task Salvar(ConversaAgendamento conversa) => conversas.Atualizar(conversa);

    private async Task<ConversaAgendamento> AbrirNova(MensagemRecebida mensagem)
    {
        var conversa = await abertura.Abrir(mensagem);
        await conversas.Adicionar(conversa);
        return conversa;
    }
}
