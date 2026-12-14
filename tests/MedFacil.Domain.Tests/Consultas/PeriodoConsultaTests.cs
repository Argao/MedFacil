using MedFacil.Domain.Consultas;

namespace MedFacil.Domain.Tests.Consultas;

public class PeriodoConsultaTests
{
    private static readonly TimeSpan MeiaHora = TimeSpan.FromMinutes(30);

    [Fact]
    public void RN01_PeriodosQueSeSobrepoemSaoDetectados()
    {
        var dasNoveAsNoveEMeia = PeriodoConsulta.Criar(new DateTime(2026, 12, 7, 9, 0, 0), MeiaHora);
        var dasNoveEQuinze = PeriodoConsulta.Criar(new DateTime(2026, 12, 7, 9, 15, 0), MeiaHora);

        Assert.True(dasNoveAsNoveEMeia.SobrepoeA(dasNoveEQuinze));
        Assert.True(dasNoveEQuinze.SobrepoeA(dasNoveAsNoveEMeia));
    }

    [Fact]
    public void RN01_PeriodosEncostadosNaoSeSobrepoem()
    {
        var dasNoveAsNoveEMeia = PeriodoConsulta.Criar(new DateTime(2026, 12, 7, 9, 0, 0), MeiaHora);
        var dasNoveEMeiaAsDez = PeriodoConsulta.Criar(new DateTime(2026, 12, 7, 9, 30, 0), MeiaHora);

        Assert.False(dasNoveAsNoveEMeia.SobrepoeA(dasNoveEMeiaAsDez));
        Assert.False(dasNoveEMeiaAsDez.SobrepoeA(dasNoveAsNoveEMeia));
    }

    [Fact]
    public void RN15_PeriodoNoPassadoLancaAgendamentoNoPassado()
    {
        var agora = new DateTime(2026, 12, 7, 10, 0, 0);
        var periodo = PeriodoConsulta.Criar(new DateTime(2026, 12, 7, 9, 0, 0), MeiaHora);

        Assert.Throws<AgendamentoNoPassadoException>(() => periodo.GarantirQueNaoEstaNoPassado(agora));
    }

    [Fact]
    public void RN15_PeriodoFuturoEhAceito()
    {
        var agora = new DateTime(2026, 12, 7, 10, 0, 0);
        var periodo = PeriodoConsulta.Criar(new DateTime(2026, 12, 7, 11, 0, 0), MeiaHora);

        periodo.GarantirQueNaoEstaNoPassado(agora);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-30)]
    public void PeriodoComDuracaoNaoPositivaEhRecusado(int minutos)
    {
        var inicio = new DateTime(2026, 12, 7, 9, 0, 0);

        Assert.Throws<ArgumentOutOfRangeException>(() => PeriodoConsulta.Criar(inicio, TimeSpan.FromMinutes(minutos)));
    }

    [Fact]
    public void FimEhOInicioMaisADuracao()
    {
        var periodo = PeriodoConsulta.Criar(new DateTime(2026, 12, 7, 9, 0, 0), MeiaHora);

        Assert.Equal(new DateTime(2026, 12, 7, 9, 30, 0), periodo.Fim);
    }

    [Fact]
    public void AntecedenciaEhADiferencaEntreInicioEAgora()
    {
        var agora = new DateTime(2026, 12, 7, 9, 0, 0);
        var periodo = PeriodoConsulta.Criar(new DateTime(2026, 12, 9, 9, 0, 0), MeiaHora);

        Assert.Equal(TimeSpan.FromHours(48), periodo.AntecedenciaEm(agora));
    }

    [Fact]
    public void PeriodosComMesmoInicioEFimSaoIguais()
    {
        var inicio = new DateTime(2026, 12, 7, 9, 0, 0);

        Assert.Equal(PeriodoConsulta.Criar(inicio, MeiaHora), PeriodoConsulta.Criar(inicio, MeiaHora));
    }

    [Fact]
    public void DiaEhADataDoInicio()
    {
        var periodo = PeriodoConsulta.Criar(new DateTime(2026, 12, 7, 9, 0, 0), MeiaHora);

        Assert.Equal(new DateOnly(2026, 12, 7), periodo.Dia);
    }
}
