namespace MedFacil.Domain.Consultas.Situacoes;

public sealed class SituacaoCanceladaConcreteState : SituacaoConsultaState
{
    internal SituacaoCanceladaConcreteState()
    {
    }

    public override string Nome => "Cancelada";
}
