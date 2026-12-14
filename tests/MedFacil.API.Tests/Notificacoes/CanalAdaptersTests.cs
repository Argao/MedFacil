using MedFacil.Domain.Notificacoes;
using MedFacil.Domain.Pacientes;
using MedFacil.Infrastructure.Notificacoes.Email;
using MedFacil.Infrastructure.Notificacoes.WhatsApp;

namespace MedFacil.API.Tests.Notificacoes;

public class CanalAdaptersTests
{
    private const string Texto = "Olá, Carla! Lembrete da sua consulta com Dra. Ana Souza em 07/12/2026 às 09:00.";

    private readonly WhatsAppGatewayFake _whatsApp = new();

    private readonly EmailGatewayFake _email = new();

    [Fact]
    public async Task WhatsAppAdapterConverteTelefoneParaE164()
    {
        await new WhatsAppCanalConcreteAdapter(_whatsApp).Enviar(new Notificacao(Contato.Criar("11987654321", email: null), Texto));

        Assert.Equal("+5511987654321", Assert.Single(_whatsApp.Enviadas).Para);
    }

    [Fact]
    public async Task WhatsAppAdapterUsaOModeloDeLembreteComOTexto()
    {
        await new WhatsAppCanalConcreteAdapter(_whatsApp).Enviar(new Notificacao(Contato.Criar("11987654321", email: null), Texto));

        var mensagem = Assert.Single(_whatsApp.Enviadas);
        Assert.Equal("lembrete_consulta", mensagem.NomeModelo);
        Assert.Equal([Texto], mensagem.Parametros);
    }

    [Fact]
    public void WhatsAppAdapterNaoAlcancaContatoSemTelefone() =>
        Assert.False(new WhatsAppCanalConcreteAdapter(_whatsApp).Alcanca(Contato.Criar(telefone: null, "carla@example.com")));

    [Fact]
    public async Task EmailAdapterMontaAssuntoECorpo()
    {
        var notificacao = new Notificacao(Contato.Criar(telefone: null, "carla@example.com"), "Consulta <hoje> & cia");

        await new EmailCanalConcreteAdapter(_email).Enviar(notificacao);

        var mensagem = Assert.Single(_email.Enviadas);
        Assert.Equal("carla@example.com", mensagem.Para);
        Assert.Equal("Lembrete de consulta", mensagem.Assunto);
        Assert.Equal("<p>Consulta &lt;hoje&gt; &amp; cia</p>", mensagem.CorpoHtml);
    }

    [Fact]
    public void EmailAdapterNaoAlcancaContatoSemEmail() =>
        Assert.False(new EmailCanalConcreteAdapter(_email).Alcanca(Contato.Criar("11987654321", email: null)));

    [Fact]
    public void AdaptersAlcancamOContatoDoSeuCanal()
    {
        var completo = Contato.Criar("11987654321", "carla@example.com");

        Assert.True(new WhatsAppCanalConcreteAdapter(_whatsApp).Alcanca(completo));
        Assert.True(new EmailCanalConcreteAdapter(_email).Alcanca(completo));
    }
}
