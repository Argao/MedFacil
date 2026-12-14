using MedFacil.Domain.Convenios;
using MedFacil.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace MedFacil.Infrastructure.Repositories;

public sealed class ConvenioRepository(MedFacilDbContext contexto) : IConvenioRepository
{
    public Task<Convenio?> ObterPorId(Guid id) => contexto.Convenios.FirstOrDefaultAsync(convenio => convenio.Id == id);

    public async Task<IReadOnlyList<Convenio>> Listar() =>
        await contexto.Convenios.OrderBy(convenio => convenio.Nome).ToListAsync();

    public async Task Adicionar(Convenio convenio)
    {
        contexto.Convenios.Add(convenio);
        await contexto.SaveChangesAsync();
    }

    public Task Atualizar(Convenio convenio) => contexto.SaveChangesAsync();
}
