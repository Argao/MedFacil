using MedFacil.Domain.Assistente.Eventos;
using MedFacil.Domain.Assistente.Observers;
using MedFacil.Domain.Notificacoes.Services;
using MedFacil.Domain.Tests.Fakes;

namespace MedFacil.Domain.Tests.Assistente.Observers;

public class EnviarRespostaAoPacienteConcreteObserverTests
{
    [Fact]
    public async Task RespostaSaiSoPeloWhatsAppDoTelefoneDaConversa()
    {
        var whatsApp = CanalNotificacaoFake.WhatsApp();
        var email = CanalNotificacaoFake.Email();

        await new EnviarRespostaAoPacienteConcreteObserver(new NotificacaoService([whatsApp, email]))
            .Tratar(new AssistenteRespondeu("11987654321", "Consulta confirmada."));

        var enviada = Assert.Single(whatsApp.Enviadas);
        Assert.Equal(("11987654321", "Consulta confirmada."), (enviada.Destinatario.Telefone, enviada.Texto));
        Assert.Empty(email.Enviadas);
    }
}
