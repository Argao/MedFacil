namespace MedFacil.Domain.Lembretes.Situacoes;

public sealed class SituacaoLembreteEnviadoConcreteState : SituacaoLembreteState
{
    internal SituacaoLembreteEnviadoConcreteState()
    {
    }

    public override string Nome => "Enviado";
}
