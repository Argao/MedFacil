using MedFacil.Domain.Consultas;
using MedFacil.Domain.Consultas.Services;

namespace MedFacil.Domain.Assistente.Comandos;

public sealed class CancelarConsultaConcreteCommand(IAgendamentoService agendamento, IConsultaRepository consultas)
    : IAgendaCommand
{
    public TipoAcao Tipo => TipoAcao.Cancelamento;

    public async Task<AcaoAssistente> Executar(ExecucaoComando execucao)
    {
        var consulta = await consultas.ObterOuFalhar(execucao.ConsultaId);
        consulta.Cancelar(execucao.Agora);
        await consultas.Atualizar(consulta);
        return new AcaoAssistente
        {
            Tipo = Tipo,
            ExecutadaEm = execucao.Agora,
            ConsultaId = consulta.Id,
            InicioAnterior = consulta.Periodo.Inicio,
        };
    }

    public async Task Desfazer(AcaoAssistente acao, DateTime agora)
    {
        var cancelada = await consultas.ObterOuFalhar(acao.ConsultaId!.Value);
        var nova = await agendamento.Agendar(MesmosDados(cancelada));
        await consultas.Adicionar(nova);
    }

    private static DadosAgendamento MesmosDados(Consulta cancelada) => new()
    {
        PacienteId = cancelada.PacienteId,
        MedicoId = cancelada.MedicoId,
        Inicio = cancelada.Periodo.Inicio,
        Tipo = cancelada.Tipo,
        ConsultaOrigemId = cancelada.ConsultaOrigemId,
    };
}
