using MedFacil.Domain.Notificacoes;
using MedFacil.Domain.Notificacoes.Services;
using MedFacil.Domain.Pacientes;
using MedFacil.Domain.Tests.Fakes;

namespace MedFacil.Domain.Tests.Notificacoes.Services;

public class NotificacaoServiceTests
{
    private readonly CanalNotificacaoFake _whatsApp = CanalNotificacaoFake.WhatsApp();

    private readonly CanalNotificacaoFake _email = CanalNotificacaoFake.Email();

    [Fact]
    public async Task CA06_EnviaPorTodosOsCanaisQueAlcancamOContato()
    {
        var notificacao = new Notificacao(Contato.Criar("11987654321", "carla@example.com"), "Olá, Carla!");

        await Servico().Enviar(notificacao);

        Assert.Equal(notificacao, Assert.Single(_whatsApp.Enviadas));
        Assert.Equal(notificacao, Assert.Single(_email.Enviadas));
    }

    [Fact]
    public async Task CA07_SoEmailQuandoNaoHaTelefone()
    {
        await Servico().Enviar(new Notificacao(Contato.Criar(telefone: null, "diego@example.com"), "Olá, Diego!"));

        Assert.Empty(_whatsApp.Enviadas);
        Assert.Single(_email.Enviadas);
    }

    public static TheoryData<Contato, int> ContatosECanais => new()
    {
        { Contato.Criar("11987654321", "carla@example.com"), 2 },
        { Contato.Criar(telefone: null, "carla@example.com"), 1 },
        { Contato.Criar("11987654321", email: null), 1 },
    };

    [Theory]
    [MemberData(nameof(ContatosECanais))]
    public async Task DevolveQuantosCanaisForamUsados(Contato contato, int canais) =>
        Assert.Equal(canais, await Servico().Enviar(new Notificacao(contato, "Olá!")));

    private NotificacaoService Servico() => new([_whatsApp, _email]);
}
