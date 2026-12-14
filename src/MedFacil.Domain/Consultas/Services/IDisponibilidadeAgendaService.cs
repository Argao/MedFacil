namespace MedFacil.Domain.Consultas.Services;

public interface IDisponibilidadeAgendaService
{
    Task<PeriodoConsulta> ObterPeriodoDisponivel(HorarioSolicitado horario);
}
