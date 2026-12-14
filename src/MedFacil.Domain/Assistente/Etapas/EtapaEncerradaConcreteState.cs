namespace MedFacil.Domain.Assistente.Etapas;

public sealed class EtapaEncerradaConcreteState : EtapaConversaState
{
    internal EtapaEncerradaConcreteState()
    {
    }

    public override string Nome => "Encerrada";
}
