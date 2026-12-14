using MedFacil.Application.Medicos;
using MedFacil.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace MedFacil.Infrastructure.Queries;

public sealed class MedicoQuery(MedFacilDbContext contexto) : IMedicoQuery
{
    public async Task<IReadOnlyList<MedicoOutput>> Listar()
    {
        var medicos = await contexto.Medicos.AsNoTracking().OrderBy(medico => medico.Nome).ToListAsync();
        return medicos.Select(MedicoOutput.De).ToList();
    }
}
