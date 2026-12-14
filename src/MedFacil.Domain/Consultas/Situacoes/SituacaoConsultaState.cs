using MedFacil.Domain.Cobrancas;
using MedFacil.Domain.Prontuarios;

namespace MedFacil.Domain.Consultas.Situacoes;

public abstract class SituacaoConsultaState
{
    public abstract string Nome { get; }

    public virtual bool OcupaHorario => false;

    public virtual SituacaoConsultaState Confirmar() => throw Recusar("confirmar");

    public virtual SituacaoConsultaState Realizar() => throw Recusar("realizar");

    public virtual SituacaoConsultaState Remarcar() => throw Recusar("remarcar");

    public virtual SituacaoConsultaState Cancelar() => throw Recusar("cancelar");

    public virtual SituacaoConsultaState RegistrarFalta() => throw Recusar("registrar falta em");

    public virtual SituacaoConsultaState DesfazerConfirmacao() => throw Recusar("desfazer a confirmação de");

    public virtual void GarantirQuePodeOriginarRetorno() =>
        throw new RetornoInvalidoException($"A consulta de origem está {Nome} e precisa estar Realizada.");

    public virtual void GarantirQuePodeSerCobrada() => throw new CobrancaNaoPermitidaException(Nome);

    public virtual void GarantirQuePodeTerAtendimento() => throw new AtendimentoNaoPermitidoException(Nome);

    public override string ToString() => Nome;

    private TransicaoSituacaoInvalidaException Recusar(string acao) => new(Nome, $"{acao} uma consulta");
}
