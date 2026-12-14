using MedFacil.Domain.Consultas;

namespace MedFacil.Domain.Assistente.Comandos;

public sealed class ConfirmarConsultaConcreteCommand(IConsultaRepository consultas) : IAgendaCommand
{
    public TipoAcao Tipo => TipoAcao.Confirmacao;

    public async Task<AcaoAssistente> Executar(ExecucaoComando execucao)
    {
        var consulta = await consultas.ObterOuFalhar(execucao.ConsultaId);
        consulta.Confirmar();
        await consultas.Atualizar(consulta);
        return new AcaoAssistente { Tipo = Tipo, ExecutadaEm = execucao.Agora, ConsultaId = consulta.Id };
    }

    public async Task Desfazer(AcaoAssistente acao, DateTime agora)
    {
        var consulta = await consultas.ObterOuFalhar(acao.ConsultaId!.Value);
        consulta.DesfazerConfirmacao();
        await consultas.Atualizar(consulta);
    }
}
