using MedFacil.Domain.Lembretes;
using MedFacil.Domain.Lembretes.Situacoes;
using MedFacil.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace MedFacil.Infrastructure.Repositories;

public sealed class LembreteRepository(MedFacilDbContext contexto) : ILembreteRepository
{
    public async Task Adicionar(Lembrete lembrete)
    {
        contexto.Lembretes.Add(lembrete);
        await contexto.SaveChangesAsync();
    }

    public Task Atualizar(Lembrete lembrete) => contexto.SaveChangesAsync();

    public Task<Lembrete?> ObterPendenteDaConsulta(Guid consultaId) =>
        Pendentes().FirstOrDefaultAsync(lembrete => lembrete.ConsultaId == consultaId);

    public async Task<IReadOnlyList<Lembrete>> ListarPendentesAte(DateTime agora) =>
        await Pendentes().Where(lembrete => lembrete.EnviarEm <= agora).OrderBy(lembrete => lembrete.EnviarEm).ToListAsync();

    private IQueryable<Lembrete> Pendentes()
    {
        var pendente = SituacoesLembrete.Pendente;
        return contexto.Lembretes.Where(lembrete => lembrete.Situacao == pendente);
    }
}
