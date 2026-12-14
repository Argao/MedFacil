using MedFacil.Domain.Pacientes;

namespace MedFacil.Domain.Notificacoes;

public interface ICanalNotificacaoAdapter
{
    bool Alcanca(Contato contato);

    Task Enviar(Notificacao notificacao);
}
