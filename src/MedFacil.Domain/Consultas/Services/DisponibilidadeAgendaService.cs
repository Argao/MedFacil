using MedFacil.Domain.Common;
using MedFacil.Domain.Medicos;

namespace MedFacil.Domain.Consultas.Services;

public sealed class DisponibilidadeAgendaService(IMedicoRepository medicos, IConsultaRepository consultas)
    : IDisponibilidadeAgendaService
{
    public async Task<PeriodoConsulta> ObterPeriodoDisponivel(HorarioSolicitado horario)
    {
        var medico = await medicos.ObterPorId(horario.MedicoId)
            ?? throw new EntidadeNaoEncontradaException("Médico", horario.MedicoId);
        var periodo = medico.PeriodoComecandoEm(horario.Inicio);
        medico.GarantirQueAtendeNo(periodo);
        await GarantirSemConflito(horario, periodo);
        return periodo;
    }

    private async Task GarantirSemConflito(HorarioSolicitado horario, PeriodoConsulta periodo)
    {
        var consultasDoDia = await consultas.ListarDoMedicoNoDia(horario.MedicoId, periodo.Dia);
        var outras = consultasDoDia.Where(consulta => consulta.Id != horario.ConsultaRemarcadaId);
        if (outras.Any(consulta => consulta.ConflitaCom(periodo)))
            throw new HorarioIndisponivelException(periodo);
    }
}
