namespace MedFacil.Domain.Assistente.Etapas;

public sealed class EtapaAguardandoEscolhaConcreteState : EtapaAtivaState
{
    internal EtapaAguardandoEscolhaConcreteState()
    {
    }

    public override string Nome => "AguardandoEscolha";

    public override void GarantirQueAguardaEscolha()
    {
    }
}
