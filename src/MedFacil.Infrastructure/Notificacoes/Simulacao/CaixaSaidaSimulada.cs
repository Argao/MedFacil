using System.Collections.Concurrent;

namespace MedFacil.Infrastructure.Notificacoes.Simulacao;

public sealed class CaixaSaidaSimulada
{
    private readonly ConcurrentQueue<NotificacaoSimulada> _enviadas = new();

    public IReadOnlyList<NotificacaoSimulada> Enviadas => _enviadas.ToList();

    public void Registrar(NotificacaoSimulada notificacao) => _enviadas.Enqueue(notificacao);
}
