namespace MedFacil.Domain.Consultas.Situacoes;

public sealed class SituacaoRealizadaConcreteState : SituacaoConsultaState
{
    internal SituacaoRealizadaConcreteState()
    {
    }

    public override string Nome => "Realizada";

    public override bool OcupaHorario => true;

    public override void GarantirQuePodeOriginarRetorno()
    {
    }

    public override void GarantirQuePodeSerCobrada()
    {
    }

    public override void GarantirQuePodeTerAtendimento()
    {
    }
}
