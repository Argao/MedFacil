using MedFacil.Application.Lembretes;

namespace MedFacil.Application.Tests.Lembretes;

public sealed class MensagemLembreteQueryFake : IMensagemLembreteQuery
{
    private readonly Dictionary<Guid, MensagemLembrete> _mensagens = [];

    public MensagemLembreteQueryFake Com(Guid consultaId, MensagemLembrete mensagem)
    {
        _mensagens[consultaId] = mensagem;
        return this;
    }

    public Task<MensagemLembrete?> Montar(Guid consultaId) => Task.FromResult(_mensagens.GetValueOrDefault(consultaId));
}
