using MedFacil.Domain.Lembretes;

namespace MedFacil.Application.Lembretes;

public interface IEnvioLembreteService
{
    Task<int> Enviar(Lembrete lembrete);
}
