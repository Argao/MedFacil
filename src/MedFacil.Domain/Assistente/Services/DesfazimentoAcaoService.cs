using MedFacil.Domain.Assistente.Comandos;
using MedFacil.Domain.Common;

namespace MedFacil.Domain.Assistente.Services;

public sealed class DesfazimentoAcaoService(AgendaCommandInvoker comandos, TimeProvider relogio)
    : IDesfazimentoAcaoService
{
    public async Task<AcaoAssistente> Desfazer(DesfazimentoAcao desfazimento)
    {
        var acao = desfazimento.Conversa.Acao(desfazimento.AcaoId);
        acao.GarantirQueAindaNaoFoiDesfeita();
        var agora = relogio.AgoraLocal();
        await comandos.Desfazer(acao, agora);
        desfazimento.Conversa.MarcarAcaoDesfeita(acao.Id, agora);
        return acao;
    }
}
