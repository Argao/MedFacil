using MedFacil.Domain.Consultas.Situacoes;

namespace MedFacil.Domain.Tests.Consultas.Situacoes;

public class SituacoesConsultaTests
{
    [Theory]
    [InlineData("Agendada", true)]
    [InlineData("Confirmada", true)]
    [InlineData("Realizada", true)]
    [InlineData("Cancelada", false)]
    [InlineData("Falta", false)]
    public void RN01_SoAgendadaConfirmadaERealizadaOcupamHorario(string nomeSituacao, bool ocupa)
    {
        Assert.Equal(ocupa, SituacoesConsulta.DoNome(nomeSituacao).OcupaHorario);
    }

    [Theory]
    [InlineData("Agendada")]
    [InlineData("Confirmada")]
    [InlineData("Realizada")]
    [InlineData("Cancelada")]
    [InlineData("Falta")]
    public void DoNomeDevolveASituacaoComAqueleNome(string nomeSituacao)
    {
        Assert.Equal(nomeSituacao, SituacoesConsulta.DoNome(nomeSituacao).Nome);
    }

    [Fact]
    public void DoNomeDevolveSempreAMesmaInstancia()
    {
        Assert.Same(SituacoesConsulta.Agendada, SituacoesConsulta.DoNome("Agendada"));
    }

    [Fact]
    public void DoNomeRecusaNomeDesconhecido()
    {
        Assert.Throws<ArgumentException>(() => SituacoesConsulta.DoNome("Pendente"));
    }
}
