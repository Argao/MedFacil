using MedFacil.Domain.Assistente.IA;
using MedFacil.Domain.Assistente.Tratamentos;
using MedFacil.Domain.Common;

namespace MedFacil.Domain.Assistente.Services;

public sealed class AssistenteAgendamento(IServicoIAAdapter servicoIA, TratamentoIntencaoResolver tratamentos)
    : IAssistenteAgendamento
{
    public async Task Atender(ConversaAgendamento conversa, MensagemRecebida mensagem)
    {
        conversa.ReceberMensagem(mensagem.Texto, mensagem.RecebidaEm);
        if (!conversa.AguardaAssistente)
            return;

        try
        {
            await Tratar(conversa, mensagem);
        }
        catch (DomainException erro)
        {
            conversa.Encaminhar(erro.Message, mensagem.RecebidaEm);
        }
    }

    private async Task Tratar(ConversaAgendamento conversa, MensagemRecebida mensagem)
    {
        var interpretacao = await servicoIA.Interpretar(conversa.ContextoPara(mensagem.Texto));
        var atendimento = new AtendimentoMensagem { Conversa = conversa, Interpretacao = interpretacao, Agora = mensagem.RecebidaEm };
        await tratamentos.Para(interpretacao.Intencao).Tratar(atendimento);
    }
}
