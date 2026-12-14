namespace MedFacil.Domain.Prontuarios.Situacoes;

public sealed class SituacaoAtendimentoEmEdicaoConcreteState : SituacaoAtendimentoState
{
    internal SituacaoAtendimentoEmEdicaoConcreteState()
    {
    }

    public override string Nome => "EmEdicao";

    public override SituacaoAtendimentoState Editar() => this;

    public override void GarantirQuePodeSerExcluido()
    {
    }

    public override SituacaoAtendimentoState Finalizar() => SituacoesAtendimento.Finalizado;
}
