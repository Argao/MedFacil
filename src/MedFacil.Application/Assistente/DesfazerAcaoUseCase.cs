using MedFacil.Domain.Assistente;
using MedFacil.Domain.Assistente.Services;
using MedFacil.Domain.Common;

namespace MedFacil.Application.Assistente;

public sealed class DesfazerAcaoUseCase(IConversaAgendamentoRepository conversas, IDesfazimentoAcaoService desfazimento)
{
    public async Task<AcaoOutput> Executar(DesfazerAcaoInput input)
    {
        var conversa = await conversas.ObterPorId(input.ConversaId)
            ?? throw new EntidadeNaoEncontradaException("Conversa", input.ConversaId);
        var acao = await desfazimento.Desfazer(new DesfazimentoAcao(conversa, input.AcaoId));
        await conversas.Atualizar(conversa);
        return AcaoOutput.De(acao);
    }
}
