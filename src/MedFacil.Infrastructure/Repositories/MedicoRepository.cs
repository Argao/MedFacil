using MedFacil.Domain.Medicos;
using MedFacil.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace MedFacil.Infrastructure.Repositories;

public sealed class MedicoRepository(MedFacilDbContext contexto) : IMedicoRepository
{
    public Task<Medico?> ObterPorId(Guid id) => contexto.Medicos.FirstOrDefaultAsync(medico => medico.Id == id);

    public async Task Adicionar(Medico medico)
    {
        contexto.Medicos.Add(medico);
        await contexto.SaveChangesAsync();
    }

    public Task Atualizar(Medico medico) => contexto.SaveChangesAsync();
}
