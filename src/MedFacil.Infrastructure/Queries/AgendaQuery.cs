using MedFacil.Application.Agendamento;
using MedFacil.Infrastructure.Persistence;
using MedFacil.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace MedFacil.Infrastructure.Queries;

public sealed class AgendaQuery(MedFacilDbContext contexto) : IAgendaQuery
{
    public async Task<IReadOnlyList<ItemAgendaOutput>> ListarDoDia(AgendaDoDiaInput input) =>
        await contexto.Consultas
            .Where(consulta => consulta.MedicoId == input.MedicoId)
            .NoDia(input.Data)
            .OrderBy(consulta => consulta.Periodo.Inicio)
            .Join(contexto.Pacientes, consulta => consulta.PacienteId, paciente => paciente.Id, (consulta, paciente) => new ItemAgendaOutput
            {
                ConsultaId = consulta.Id,
                Inicio = consulta.Periodo.Inicio,
                Fim = consulta.Periodo.Fim,
                PacienteId = paciente.Id,
                PacienteNome = paciente.Nome,
                Tipo = consulta.Tipo,
                Situacao = consulta.Situacao.Nome,
            })
            .ToListAsync();
}
