using MedFacil.Domain.Assistente;
using MedFacil.Domain.Assistente.Services;
using MedFacil.Domain.Pacientes;

namespace MedFacil.Application.Assistente;

public sealed class ResponderMensagemUseCase(IConversaService conversas, IAssistenteAgendamento assistente)
{
    public async Task<RespostaAssistenteOutput> Executar(MensagemRecebida recebida)
    {
        var mensagem = recebida with { Telefone = Contato.NormalizarTelefone(recebida.Telefone) };
        var conversa = await conversas.ObterOuAbrir(mensagem);
        await assistente.Atender(conversa, mensagem);
        await conversas.Salvar(conversa);
        return RespostaAssistenteOutput.De(conversa);
    }
}
