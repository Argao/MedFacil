namespace MedFacil.Domain.Lembretes;

public interface ILembreteRepository
{
    Task Adicionar(Lembrete lembrete);

    Task Atualizar(Lembrete lembrete);

    Task<Lembrete?> ObterPendenteDaConsulta(Guid consultaId);

    Task<IReadOnlyList<Lembrete>> ListarPendentesAte(DateTime agora);
}
