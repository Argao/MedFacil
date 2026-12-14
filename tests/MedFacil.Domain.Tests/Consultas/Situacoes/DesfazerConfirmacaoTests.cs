using MedFacil.Domain.Consultas;
using MedFacil.Domain.Consultas.Situacoes;
using MedFacil.Domain.Tests.Fakes;

namespace MedFacil.Domain.Tests.Consultas.Situacoes;

public class DesfazerConfirmacaoTests
{
    [Fact]
    public void CA13_ConfirmadaAoDesfazerConfirmacaoVoltaAAgendada() =>
        Assert.Same(SituacoesConsulta.Agendada, SituacoesConsulta.Confirmada.DesfazerConfirmacao());

    [Theory]
    [InlineData("Agendada")]
    [InlineData("Realizada")]
    [InlineData("Cancelada")]
    [InlineData("Falta")]
    public void SoConfirmadaPodeDesfazerConfirmacao(string situacao) =>
        Assert.Throws<TransicaoSituacaoInvalidaException>(() => SituacoesConsulta.DoNome(situacao).DesfazerConfirmacao());

    [Fact]
    public void ConsultaConfirmadaAoDesfazerConfirmacaoFicaAgendada()
    {
        var consulta = new ConsultaBuilder().Confirmada().Criar();

        consulta.DesfazerConfirmacao();

        Assert.Same(SituacoesConsulta.Agendada, consulta.Situacao);
    }
}
