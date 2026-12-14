using MedFacil.Domain.Assistente.Eventos;
using MedFacil.Domain.Common.Eventos;
using MedFacil.Domain.Notificacoes;
using MedFacil.Domain.Notificacoes.Services;
using MedFacil.Domain.Pacientes;

namespace MedFacil.Domain.Assistente.Observers;

public sealed class EnviarRespostaAoPacienteConcreteObserver(INotificacaoService notificacoes)
    : IDomainEventObserver<AssistenteRespondeu>
{
    public Task Tratar(AssistenteRespondeu evento) =>
        notificacoes.Enviar(new Notificacao(Contato.Criar(evento.Telefone, email: null), evento.Texto));
}
