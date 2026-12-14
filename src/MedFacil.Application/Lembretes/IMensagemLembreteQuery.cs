namespace MedFacil.Application.Lembretes;

public interface IMensagemLembreteQuery
{
    Task<MensagemLembrete?> Montar(Guid consultaId);
}
