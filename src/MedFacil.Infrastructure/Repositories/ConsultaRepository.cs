using MedFacil.Domain.Consultas;
using MedFacil.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace MedFacil.Infrastructure.Repositories;

public sealed class ConsultaRepository(MedFacilDbContext contexto) : IConsultaRepository
{
    public Task<Consulta?> ObterPorId(Guid id) => contexto.Consultas.FirstOrDefaultAsync(consulta => consulta.Id == id);

    public async Task<IReadOnlyList<Consulta>> ListarDoMedicoNoDia(Guid medicoId, DateOnly dia) =>
        await contexto.Consultas.Where(consulta => consulta.MedicoId == medicoId).NoDia(dia).ToListAsync();

    public async Task Adicionar(Consulta consulta)
    {
        contexto.Consultas.Add(consulta);
        await contexto.SaveChangesAsync();
    }

    public Task Atualizar(Consulta consulta) => contexto.SaveChangesAsync();
}
