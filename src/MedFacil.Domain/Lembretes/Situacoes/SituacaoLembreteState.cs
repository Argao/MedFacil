using MedFacil.Domain.Consultas;

namespace MedFacil.Domain.Lembretes.Situacoes;

public abstract class SituacaoLembreteState
{
    public abstract string Nome { get; }

    public virtual SituacaoLembreteState Enviar() => throw Recusar("enviar");

    public virtual SituacaoLembreteState Cancelar() => throw Recusar("cancelar");

    public override string ToString() => Nome;

    private TransicaoSituacaoInvalidaException Recusar(string acao) => new(Nome, $"{acao} um lembrete");
}
