using MedFacil.Infrastructure.Notificacoes.Email;

namespace MedFacil.API.Tests.Notificacoes;

public sealed class EmailGatewayFake : IEmailGatewayAdaptee
{
    public List<MensagemEmail> Enviadas { get; } = [];

    public Task Enviar(MensagemEmail mensagem)
    {
        Enviadas.Add(mensagem);
        return Task.CompletedTask;
    }
}
