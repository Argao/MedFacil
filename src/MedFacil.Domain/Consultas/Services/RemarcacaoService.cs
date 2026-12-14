using MedFacil.Domain.Common;

namespace MedFacil.Domain.Consultas.Services;

public sealed class RemarcacaoService(IDisponibilidadeAgendaService disponibilidade, TimeProvider relogio)
    : IRemarcacaoService
{
    public async Task Remarcar(Consulta consulta, DateTime novoInicio)
    {
        var horario = new HorarioSolicitado
        {
            MedicoId = consulta.MedicoId,
            Inicio = novoInicio,
            ConsultaRemarcadaId = consulta.Id,
        };
        var periodo = await disponibilidade.ObterPeriodoDisponivel(horario);
        consulta.Remarcar(periodo, relogio.AgoraLocal());
    }
}
