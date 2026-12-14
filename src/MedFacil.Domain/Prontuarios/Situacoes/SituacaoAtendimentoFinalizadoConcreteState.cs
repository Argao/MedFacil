namespace MedFacil.Domain.Prontuarios.Situacoes;

public sealed class SituacaoAtendimentoFinalizadoConcreteState : SituacaoAtendimentoState
{
    internal SituacaoAtendimentoFinalizadoConcreteState()
    {
    }

    public override string Nome => "Finalizado";

    public override void GarantirQueAceitaAdendo()
    {
    }
}
