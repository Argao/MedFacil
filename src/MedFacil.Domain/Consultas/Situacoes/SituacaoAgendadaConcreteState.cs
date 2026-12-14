namespace MedFacil.Domain.Consultas.Situacoes;

public sealed class SituacaoAgendadaConcreteState : SituacaoAtivaState
{
    internal SituacaoAgendadaConcreteState()
    {
    }

    public override string Nome => "Agendada";

    public override SituacaoConsultaState Confirmar() => SituacoesConsulta.Confirmada;
}
