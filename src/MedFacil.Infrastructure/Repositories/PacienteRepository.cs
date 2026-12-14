using MedFacil.Domain.Pacientes;
using MedFacil.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace MedFacil.Infrastructure.Repositories;

public sealed class PacienteRepository(MedFacilDbContext contexto) : IPacienteRepository
{
    public Task<bool> Existe(Guid id) => contexto.Pacientes.AnyAsync(paciente => paciente.Id == id);

    public Task<Paciente?> ObterPorId(Guid id) => contexto.Pacientes.FirstOrDefaultAsync(paciente => paciente.Id == id);

    public Task<Guid?> IdDoCpf(Cpf cpf) =>
        contexto.Pacientes.Where(paciente => paciente.Cpf == cpf).Select(paciente => (Guid?)paciente.Id).FirstOrDefaultAsync();

    public async Task Adicionar(Paciente paciente)
    {
        contexto.Pacientes.Add(paciente);
        await contexto.SaveChangesAsync();
    }

    public Task Atualizar(Paciente paciente) => contexto.SaveChangesAsync();
}
