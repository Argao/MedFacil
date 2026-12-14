namespace MedFacil.Domain.Lembretes.Situacoes;

public sealed class SituacaoLembretePendenteConcreteState : SituacaoLembreteState
{
    internal SituacaoLembretePendenteConcreteState()
    {
    }

    public override string Nome => "Pendente";

    public override SituacaoLembreteState Enviar() => SituacoesLembrete.Enviado;

    public override SituacaoLembreteState Cancelar() => SituacoesLembrete.Cancelado;
}
