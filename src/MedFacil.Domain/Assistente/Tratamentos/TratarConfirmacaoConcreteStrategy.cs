using MedFacil.Domain.Assistente.Comandos;
using MedFacil.Domain.Assistente.IA;

namespace MedFacil.Domain.Assistente.Tratamentos;

public sealed class TratarConfirmacaoConcreteStrategy(AgendaCommandInvoker comandos) : ITratamentoIntencaoStrategy
{
    public IntencaoPaciente Intencao => IntencaoPaciente.Confirmar;

    public async Task Tratar(AtendimentoMensagem atendimento)
    {
        var conversa = atendimento.Conversa;
        var acao = await comandos.Executar(TipoAcao.Confirmacao, atendimento.ExecucaoSobreAConsulta());
        conversa.Concluir(acao, RespostasAssistente.Confirmada(conversa.ResumoAtendido().InicioConsulta));
    }
}
