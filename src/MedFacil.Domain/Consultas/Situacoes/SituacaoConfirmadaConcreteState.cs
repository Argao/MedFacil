namespace MedFacil.Domain.Consultas.Situacoes;

public sealed class SituacaoConfirmadaConcreteState : SituacaoAtivaState
{
    internal SituacaoConfirmadaConcreteState()
    {
    }

    public override string Nome => "Confirmada";

    public override SituacaoConsultaState Realizar() => SituacoesConsulta.Realizada;

    public override SituacaoConsultaState DesfazerConfirmacao() => SituacoesConsulta.Agendada;
}
