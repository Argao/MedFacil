namespace MedFacil.Domain.Consultas.Situacoes;

public abstract class SituacaoAtivaState : SituacaoConsultaState
{
    public override bool OcupaHorario => true;

    public override SituacaoConsultaState Remarcar() => SituacoesConsulta.Agendada;

    public override SituacaoConsultaState Cancelar() => SituacoesConsulta.Cancelada;

    public override SituacaoConsultaState RegistrarFalta() => SituacoesConsulta.Falta;
}
