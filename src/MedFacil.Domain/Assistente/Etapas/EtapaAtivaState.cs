namespace MedFacil.Domain.Assistente.Etapas;

public abstract class EtapaAtivaState : EtapaConversaState
{
    public override bool AguardaAssistente => true;

    public override EtapaConversaState OferecerHorarios() => EtapasConversa.AguardandoEscolha;

    public override EtapaConversaState Encerrar() => EtapasConversa.Encerrada;

    public override EtapaConversaState Encaminhar() => EtapasConversa.Encaminhada;
}
