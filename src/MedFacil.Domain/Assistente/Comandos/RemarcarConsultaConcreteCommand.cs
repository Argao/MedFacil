using MedFacil.Domain.Consultas;
using MedFacil.Domain.Consultas.Services;

namespace MedFacil.Domain.Assistente.Comandos;

public sealed class RemarcarConsultaConcreteCommand(IRemarcacaoService remarcacao, IConsultaRepository consultas)
    : IAgendaCommand
{
    public TipoAcao Tipo => TipoAcao.Remarcacao;

    public async Task<AcaoAssistente> Executar(ExecucaoComando execucao)
    {
        var consulta = await consultas.ObterOuFalhar(execucao.ConsultaId);
        var inicioAnterior = consulta.Periodo.Inicio;
        await remarcacao.Remarcar(consulta, execucao.NovoInicio!.Value);
        await consultas.Atualizar(consulta);
        return new AcaoAssistente
        {
            Tipo = Tipo,
            ExecutadaEm = execucao.Agora,
            ConsultaId = consulta.Id,
            InicioAnterior = inicioAnterior,
            InicioNovo = consulta.Periodo.Inicio,
        };
    }

    public async Task Desfazer(AcaoAssistente acao, DateTime agora)
    {
        var consulta = await consultas.ObterOuFalhar(acao.ConsultaId!.Value);
        if (consulta.AlteracaoViraFalta(agora))
            throw new AcaoNaoPodeSerDesfeitaException("A consulta é em menos de 24 horas: voltar ao horário anterior viraria falta.");

        await remarcacao.Remarcar(consulta, acao.InicioAnterior!.Value);
        await consultas.Atualizar(consulta);
    }
}
