using MedFacil.Domain.Assistente.Comandos;
using MedFacil.Domain.Assistente.IA;

namespace MedFacil.Domain.Assistente.Tratamentos;

public sealed class TratarEscolhaHorarioConcreteStrategy(AgendaCommandInvoker comandos) : ITratamentoIntencaoStrategy
{
    public IntencaoPaciente Intencao => IntencaoPaciente.EscolherHorario;

    public async Task Tratar(AtendimentoMensagem atendimento)
    {
        var conversa = atendimento.Conversa;
        var escolhido = conversa.HorarioEscolhido(atendimento.Interpretacao.HorarioEscolhido);
        conversa.GarantirAntecedenciaParaAlterar(atendimento.Agora);
        var acao = await comandos.Executar(TipoAcao.Remarcacao, atendimento.ExecucaoSobreAConsulta() with { NovoInicio = escolhido });
        conversa.Concluir(acao, RespostasAssistente.Remarcada(escolhido));
    }
}
