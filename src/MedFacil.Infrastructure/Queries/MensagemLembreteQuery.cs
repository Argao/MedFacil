using MedFacil.Application.Lembretes;
using MedFacil.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace MedFacil.Infrastructure.Queries;

public sealed class MensagemLembreteQuery(MedFacilDbContext contexto) : IMensagemLembreteQuery
{
    public Task<MensagemLembrete?> Montar(Guid consultaId) =>
        contexto.Consultas
            .AsNoTracking()
            .Where(consulta => consulta.Id == consultaId)
            .Join(contexto.Pacientes, consulta => consulta.PacienteId, paciente => paciente.Id, (consulta, paciente) => new { consulta, paciente })
            .Join(contexto.Medicos, par => par.consulta.MedicoId, medico => medico.Id, (par, medico) => new MensagemLembrete
            {
                PacienteNome = par.paciente.Nome,
                MedicoNome = medico.Nome,
                Inicio = par.consulta.Periodo.Inicio,
                Contato = par.paciente.Contato,
            })
            .FirstOrDefaultAsync();
}
