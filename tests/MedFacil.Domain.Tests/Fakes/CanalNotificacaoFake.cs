using MedFacil.Domain.Notificacoes;
using MedFacil.Domain.Pacientes;

namespace MedFacil.Domain.Tests.Fakes;

public sealed class CanalNotificacaoFake(Func<Contato, bool> alcanca) : ICanalNotificacaoAdapter
{
    private readonly List<Notificacao> _enviadas = [];

    public IReadOnlyList<Notificacao> Enviadas => _enviadas;

    public static CanalNotificacaoFake WhatsApp() => new(contato => contato.TemTelefone);

    public static CanalNotificacaoFake Email() => new(contato => contato.TemEmail);

    public bool Alcanca(Contato contato) => alcanca(contato);

    public Task Enviar(Notificacao notificacao)
    {
        _enviadas.Add(notificacao);
        return Task.CompletedTask;
    }
}
