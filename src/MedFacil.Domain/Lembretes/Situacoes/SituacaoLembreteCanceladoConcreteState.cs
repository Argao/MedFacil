namespace MedFacil.Domain.Lembretes.Situacoes;

public sealed class SituacaoLembreteCanceladoConcreteState : SituacaoLembreteState
{
    internal SituacaoLembreteCanceladoConcreteState()
    {
    }

    public override string Nome => "Cancelado";
}
