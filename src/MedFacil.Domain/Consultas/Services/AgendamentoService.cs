using MedFacil.Domain.Consultas.Factories;

namespace MedFacil.Domain.Consultas.Services;

public sealed class AgendamentoService(IDisponibilidadeAgendaService disponibilidade, ConsultaFactoryResolver factories)
    : IAgendamentoService
{
    public async Task<Consulta> Agendar(DadosAgendamento dados)
    {
        var horario = new HorarioSolicitado { MedicoId = dados.MedicoId, Inicio = dados.Inicio };
        var periodo = await disponibilidade.ObterPeriodoDisponivel(horario);
        return await factories.Para(dados.Tipo).Criar(dados, periodo);
    }
}
