using MedFacil.Domain.Consultas;
using MedFacil.Domain.Lembretes.Situacoes;

namespace MedFacil.Domain.Tests.Lembretes.Situacoes;

public class SituacaoLembreteStateTests
{
    [Fact]
    public void PendenteEnviadoFicaEnviado() =>
        Assert.Same(SituacoesLembrete.Enviado, SituacoesLembrete.Pendente.Enviar());

    [Fact]
    public void PendenteCanceladoFicaCancelado() =>
        Assert.Same(SituacoesLembrete.Cancelado, SituacoesLembrete.Pendente.Cancelar());

    [Fact]
    public void CA09_EnviadoNaoPodeSerEnviadoDeNovo() =>
        Assert.Throws<TransicaoSituacaoInvalidaException>(() => SituacoesLembrete.Enviado.Enviar());

    [Fact]
    public void CA10_CanceladoNaoPodeSerEnviado() =>
        Assert.Throws<TransicaoSituacaoInvalidaException>(() => SituacoesLembrete.Cancelado.Enviar());

    [Theory]
    [InlineData("Enviado")]
    [InlineData("Cancelado")]
    public void SituacoesFinaisNaoPodemSerCanceladas(string nome) =>
        Assert.Throws<TransicaoSituacaoInvalidaException>(() => SituacoesLembrete.DoNome(nome).Cancelar());

    [Theory]
    [InlineData("Pendente")]
    [InlineData("Enviado")]
    [InlineData("Cancelado")]
    public void DoNomeDevolveASituacaoComAqueleNome(string nome) =>
        Assert.Equal(nome, SituacoesLembrete.DoNome(nome).Nome);

    [Fact]
    public void DoNomeDesconhecidoEhRecusado() =>
        Assert.Throws<ArgumentException>(() => SituacoesLembrete.DoNome("Lido"));
}
