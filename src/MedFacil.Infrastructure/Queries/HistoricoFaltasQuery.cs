using MedFacil.Application.Assistente;
using MedFacil.Domain.Common;
using MedFacil.Domain.Consultas;
using MedFacil.Domain.Consultas.Situacoes;
using MedFacil.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace MedFacil.Infrastructure.Queries;

public sealed class HistoricoFaltasQuery(MedFacilDbContext contexto, TimeProvider relogio) : IHistoricoFaltasQuery
{
    private const int PeriodoEmMeses = 12;

    private const int MinimoDeFaltas = 2;

    public async Task<bool> TemHistoricoDeFaltas(Guid pacienteId) =>
        await FaltasRecentes().CountAsync(consulta => consulta.PacienteId == pacienteId) >= MinimoDeFaltas;

    public async Task<IReadOnlyList<AlertaFaltasOutput>> ListarAlertas() =>
        await FaltasRecentes()
            .GroupBy(consulta => consulta.PacienteId)
            .Select(grupo => new { PacienteId = grupo.Key, Faltas = grupo.Count() })
            .Where(contagem => contagem.Faltas >= MinimoDeFaltas)
            .Join(contexto.Pacientes, contagem => contagem.PacienteId, paciente => paciente.Id, (contagem, paciente) => new AlertaFaltasOutput
            {
                PacienteId = paciente.Id,
                PacienteNome = paciente.Nome,
                Faltas = contagem.Faltas,
            })
            .ToListAsync();

    private IQueryable<Consulta> FaltasRecentes()
    {
        var (falta, desde) = (SituacoesConsulta.Falta, relogio.AgoraLocal().AddMonths(-PeriodoEmMeses));
        return contexto.Consultas.AsNoTracking().Where(consulta => consulta.Situacao == falta && consulta.Periodo.Inicio >= desde);
    }
}
