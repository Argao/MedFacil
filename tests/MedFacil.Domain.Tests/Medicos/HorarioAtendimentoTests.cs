using MedFacil.Domain.Consultas;
using MedFacil.Domain.Medicos;

namespace MedFacil.Domain.Tests.Medicos;

public class HorarioAtendimentoTests
{
    private static readonly TimeSpan MeiaHora = TimeSpan.FromMinutes(30);

    private static readonly HorarioAtendimento SegundaDeManha =
        HorarioAtendimento.Criar(DayOfWeek.Monday, FaixaHorario.Criar(new TimeOnly(8, 0), new TimeOnly(12, 0)));

    [Fact]
    public void RN02_ContemPeriodoDentroDaFaixa()
    {
        var segundaAsNove = PeriodoConsulta.Criar(new DateTime(2026, 12, 7, 9, 0, 0), MeiaHora);

        Assert.True(SegundaDeManha.Contem(segundaAsNove));
    }

    [Fact]
    public void RN02_ContemPeriodoQueTerminaNoFimDaFaixa()
    {
        var segundaAsOnzeEMeia = PeriodoConsulta.Criar(new DateTime(2026, 12, 7, 11, 30, 0), MeiaHora);

        Assert.True(SegundaDeManha.Contem(segundaAsOnzeEMeia));
    }

    [Fact]
    public void RN02_NaoContemPeriodoEmOutroDiaDaSemana()
    {
        var tercaAsNove = PeriodoConsulta.Criar(new DateTime(2026, 12, 8, 9, 0, 0), MeiaHora);

        Assert.False(SegundaDeManha.Contem(tercaAsNove));
    }

    [Fact]
    public void RN02_NaoContemPeriodoQueUltrapassaOFimDaFaixa()
    {
        var segundaAsOnzeEQuarenta = PeriodoConsulta.Criar(new DateTime(2026, 12, 7, 11, 40, 0), MeiaHora);

        Assert.False(SegundaDeManha.Contem(segundaAsOnzeEQuarenta));
    }

    [Fact]
    public void RN02_NaoContemPeriodoQueComecaAntesDaFaixa()
    {
        var segundaAsSeteEMeia = PeriodoConsulta.Criar(new DateTime(2026, 12, 7, 7, 30, 0), MeiaHora);

        Assert.False(SegundaDeManha.Contem(segundaAsSeteEMeia));
    }

    [Fact]
    public void FaixaComFimAntesDoInicioEhRecusada()
    {
        Assert.Throws<FaixaHorarioInvalidaException>(() => FaixaHorario.Criar(new TimeOnly(12, 0), new TimeOnly(8, 0)));
    }
}
