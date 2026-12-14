using MedFacil.Application.Assistente;
using MedFacil.Domain.Assistente;
using MedFacil.Domain.Consultas.Situacoes;
using MedFacil.Domain.Pacientes;
using MedFacil.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace MedFacil.Infrastructure.Queries;

public sealed class ConsultaAlvoQuery(MedFacilDbContext contexto) : IConsultaAlvoQuery
{
    public async Task<ConsultaAlvo?> ProximaDoTelefone(TelefoneEmData busca)
    {
        var telefone = Contato.NormalizarTelefone(busca.Telefone);
        var paciente = await contexto.Pacientes.AsNoTracking()
            .FirstOrDefaultAsync(item => item.Contato != null && item.Contato.Telefone == telefone);
        return paciente is null ? null : await AlvoDo(paciente, busca.Agora);
    }

    private async Task<ConsultaAlvo> AlvoDo(Paciente paciente, DateTime agora)
    {
        var resumo = await ProximoResumo(paciente, agora);
        return new ConsultaAlvo { PacienteId = paciente.Id, ConsultaId = resumo?.ConsultaId, Resumo = resumo?.Resumo };
    }

    private Task<ResumoComConsulta?> ProximoResumo(Paciente paciente, DateTime agora)
    {
        var (agendada, confirmada) = (SituacoesConsulta.Agendada, SituacoesConsulta.Confirmada);
        return contexto.Consultas.AsNoTracking()
            .Where(consulta => consulta.PacienteId == paciente.Id && consulta.Periodo.Inicio >= agora)
            .Where(consulta => consulta.Situacao == agendada || consulta.Situacao == confirmada)
            .OrderBy(consulta => consulta.Periodo.Inicio)
            .Join(contexto.Medicos, consulta => consulta.MedicoId, medico => medico.Id, (consulta, medico) => new ResumoComConsulta(
                consulta.Id,
                new ResumoConsulta
                {
                    PacienteNome = paciente.Nome,
                    MedicoId = medico.Id,
                    MedicoNome = medico.Nome,
                    InicioConsulta = consulta.Periodo.Inicio,
                }))
            .FirstOrDefaultAsync();
    }

    private sealed record ResumoComConsulta(Guid ConsultaId, ResumoConsulta Resumo);
}
