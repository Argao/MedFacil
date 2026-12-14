namespace MedFacil.Domain.Notificacoes.Services;

public interface INotificacaoService
{
    Task<int> Enviar(Notificacao notificacao);
}
