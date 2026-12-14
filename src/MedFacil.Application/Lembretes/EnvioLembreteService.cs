using MedFacil.Domain.Common;
using MedFacil.Domain.Lembretes;
using MedFacil.Domain.Notificacoes.Services;

namespace MedFacil.Application.Lembretes;

public sealed class EnvioLembreteService(IMensagemLembreteQuery mensagens, INotificacaoService notificacoes)
    : IEnvioLembreteService
{
    public async Task<int> Enviar(Lembrete lembrete)
    {
        var mensagem = await mensagens.Montar(lembrete.ConsultaId)
            ?? throw new EntidadeNaoEncontradaException("Consulta", lembrete.ConsultaId);
        return mensagem.Contato is { } contato ? await notificacoes.Enviar(mensagem.ParaNotificacao(contato)) : 0;
    }
}
