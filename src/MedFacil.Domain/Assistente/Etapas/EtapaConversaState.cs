namespace MedFacil.Domain.Assistente.Etapas;

public abstract class EtapaConversaState
{
    public abstract string Nome { get; }

    public virtual bool AguardaAssistente => false;

    public virtual EtapaConversaState OferecerHorarios() => throw Recusar("oferecer horários em");

    public virtual EtapaConversaState Encerrar() => throw Recusar("encerrar");

    public virtual EtapaConversaState Encaminhar() => throw Recusar("encaminhar");

    public virtual void GarantirQueAguardaEscolha() => throw Recusar("escolher horário em");

    public override string ToString() => Nome;

    private TransicaoEtapaInvalidaException Recusar(string acao) => new(Nome, acao);
}
