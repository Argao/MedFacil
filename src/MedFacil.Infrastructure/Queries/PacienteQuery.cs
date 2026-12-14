using MedFacil.Application.Pacientes;
using MedFacil.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace MedFacil.Infrastructure.Queries;

public sealed class PacienteQuery(MedFacilDbContext contexto) : IPacienteQuery
{
    public async Task<IReadOnlyList<PacienteOutput>> BuscarPorNome(string nome)
    {
        var padrao = $"%{nome}%";
        var pacientes = await contexto.Pacientes.AsNoTracking()
            .Where(paciente => EF.Functions.Like(paciente.Nome, padrao))
            .OrderBy(paciente => paciente.Nome)
            .ToListAsync();
        return pacientes.Select(PacienteOutput.De).ToList();
    }

    public async Task<PacienteOutput?> Obter(Guid id)
    {
        var paciente = await contexto.Pacientes.AsNoTracking().FirstOrDefaultAsync(item => item.Id == id);
        return paciente is null ? null : PacienteOutput.De(paciente);
    }
}
