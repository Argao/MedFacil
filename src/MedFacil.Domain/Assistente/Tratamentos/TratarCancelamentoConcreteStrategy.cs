using MedFacil.Domain.Assistente.Comandos;
using MedFacil.Domain.Assistente.IA;

namespace MedFacil.Domain.Assistente.Tratamentos;

public sealed class TratarCancelamentoConcreteStrategy(AgendaCommandInvoker comandos) : ITratamentoIntencaoStrategy
{
    public IntencaoPaciente Intencao => IntencaoPaciente.Cancelar;

    public async Task Tratar(AtendimentoMensagem atendimento)
    {
        var conversa = atendimento.Conversa;
        conversa.GarantirAntecedenciaParaAlterar(atendimento.Agora);
        var acao = await comandos.Executar(TipoAcao.Cancelamento, atendimento.ExecucaoSobreAConsulta());
        conversa.Concluir(acao, RespostasAssistente.Cancelada(conversa.ResumoAtendido().InicioConsulta));
    }
}
