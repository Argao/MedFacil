using System.Net;
using MedFacil.Domain.Notificacoes;
using MedFacil.Domain.Pacientes;

namespace MedFacil.Infrastructure.Notificacoes.Email;

public sealed class EmailCanalConcreteAdapter(IEmailGatewayAdaptee gateway) : ICanalNotificacaoAdapter
{
    private const string AssuntoLembrete = "Lembrete de consulta";

    public bool Alcanca(Contato contato) => contato.TemEmail;

    public Task Enviar(Notificacao notificacao) => gateway.Enviar(new MensagemEmail
    {
        Para = notificacao.Destinatario.Email!,
        Assunto = AssuntoLembrete,
        CorpoHtml = $"<p>{WebUtility.HtmlEncode(notificacao.Texto)}</p>",
    });
}
