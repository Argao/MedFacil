using MedFacil.Domain.Prontuarios;
using MedFacil.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace MedFacil.Infrastructure.Repositories;

public sealed class ProntuarioRepository(MedFacilDbContext contexto) : IProntuarioRepository
{
    public Task<Prontuario?> ObterDoPaciente(Guid pacienteId) =>
        contexto.Prontuarios.FirstOrDefaultAsync(prontuario => prontuario.PacienteId == pacienteId);

    public Task<Prontuario?> ObterPelaConsulta(Guid consultaId) =>
        contexto.Prontuarios.FirstOrDefaultAsync(prontuario =>
            prontuario.Atendimentos.Any(atendimento => atendimento.ConsultaId == consultaId));

    public async Task Adicionar(Prontuario prontuario)
    {
        contexto.Prontuarios.Add(prontuario);
        await contexto.SaveChangesAsync();
    }

    public Task Atualizar(Prontuario prontuario) => contexto.SaveChangesAsync();

    public async Task Excluir(Prontuario prontuario)
    {
        contexto.Prontuarios.Remove(prontuario);
        await contexto.SaveChangesAsync();
    }
}
