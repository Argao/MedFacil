using MedFacil.Domain.Notificacoes;
using MedFacil.Domain.Pacientes;

namespace MedFacil.Infrastructure.Notificacoes.WhatsApp;

public sealed class WhatsAppCanalConcreteAdapter(IWhatsAppGatewayAdaptee gateway) : ICanalNotificacaoAdapter
{
    private const string CodigoDoBrasil = "+55";

    private const string ModeloLembrete = "lembrete_consulta";

    public bool Alcanca(Contato contato) => contato.TemTelefone;

    public Task Enviar(Notificacao notificacao) => gateway.EnviarModelo(new MensagemModeloWhatsApp
    {
        Para = CodigoDoBrasil + notificacao.Destinatario.Telefone,
        NomeModelo = ModeloLembrete,
        Parametros = [notificacao.Texto],
    });
}
