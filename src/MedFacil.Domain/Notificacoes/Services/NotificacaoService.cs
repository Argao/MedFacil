namespace MedFacil.Domain.Notificacoes.Services;

public sealed class NotificacaoService(IEnumerable<ICanalNotificacaoAdapter> canais) : INotificacaoService
{
    public async Task<int> Enviar(Notificacao notificacao)
    {
        var alcancam = canais.Where(canal => canal.Alcanca(notificacao.Destinatario)).ToList();
        await Task.WhenAll(alcancam.Select(canal => canal.Enviar(notificacao)));
        return alcancam.Count;
    }
}
