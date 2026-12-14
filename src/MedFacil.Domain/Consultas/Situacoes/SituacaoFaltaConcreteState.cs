namespace MedFacil.Domain.Consultas.Situacoes;

public sealed class SituacaoFaltaConcreteState : SituacaoConsultaState
{
    internal SituacaoFaltaConcreteState()
    {
    }

    public override string Nome => "Falta";
}
