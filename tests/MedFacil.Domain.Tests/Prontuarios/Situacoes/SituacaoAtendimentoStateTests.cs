using MedFacil.Domain.Consultas;
using MedFacil.Domain.Prontuarios;
using MedFacil.Domain.Prontuarios.Situacoes;

namespace MedFacil.Domain.Tests.Prontuarios.Situacoes;

public class SituacaoAtendimentoStateTests
{
    private static readonly SituacaoAtendimentoState EmEdicao = SituacoesAtendimento.EmEdicao;

    private static readonly SituacaoAtendimentoState Finalizado = SituacoesAtendimento.Finalizado;

    [Fact]
    public void EmEdicaoEditarContinuaEmEdicao() => Assert.Same(EmEdicao, EmEdicao.Editar());

    [Fact]
    public void EmEdicaoAceitaExcluir() => EmEdicao.GarantirQuePodeSerExcluido();

    [Fact]
    public void EmEdicaoFinalizarPassaAFinalizado() => Assert.Same(Finalizado, EmEdicao.Finalizar());

    [Fact]
    public void FinalizadoAceitaAdendo() => Finalizado.GarantirQueAceitaAdendo();

    [Fact]
    public void CA07_FinalizadoRecusaEditarEExcluir()
    {
        Assert.Throws<AtendimentoFinalizadoException>(Finalizado.Editar);
        Assert.Throws<AtendimentoFinalizadoException>(Finalizado.GarantirQuePodeSerExcluido);
    }

    [Fact]
    public void FinalizadoNaoPodeSerFinalizadoDeNovo() =>
        Assert.Throws<TransicaoSituacaoInvalidaException>(Finalizado.Finalizar);

    [Fact]
    public void CA09_EmEdicaoRecusaAdendo() =>
        Assert.Throws<AdendoEmAtendimentoEmEdicaoException>(EmEdicao.GarantirQueAceitaAdendo);

    [Theory]
    [InlineData("EmEdicao")]
    [InlineData("Finalizado")]
    public void DoNomeDevolveASituacao(string nome) => Assert.Equal(nome, SituacoesAtendimento.DoNome(nome).Nome);

    [Fact]
    public void DoNomeDesconhecidoEhRecusado() => Assert.Throws<ArgumentException>(() => SituacoesAtendimento.DoNome("Rascunho"));
}
