using MedFacil.Domain.Assistente.IA;

namespace MedFacil.Domain.Assistente.Tratamentos;

public sealed class TratarOutroConcreteStrategy : ITratamentoIntencaoStrategy
{
    public IntencaoPaciente Intencao => IntencaoPaciente.Outro;

    public Task Tratar(AtendimentoMensagem atendimento) => throw new MensagemNaoCompreendidaException();
}
