using MedFacil.Domain.Consultas;

namespace MedFacil.Domain.Prontuarios.Situacoes;

public abstract class SituacaoAtendimentoState
{
    public abstract string Nome { get; }

    public virtual SituacaoAtendimentoState Editar() => throw new AtendimentoFinalizadoException("editado");

    public virtual void GarantirQuePodeSerExcluido() => throw new AtendimentoFinalizadoException("excluído");

    public virtual SituacaoAtendimentoState Finalizar() => throw new TransicaoSituacaoInvalidaException(Nome, "finalizar um atendimento");

    public virtual void GarantirQueAceitaAdendo() => throw new AdendoEmAtendimentoEmEdicaoException();

    public override string ToString() => Nome;
}
