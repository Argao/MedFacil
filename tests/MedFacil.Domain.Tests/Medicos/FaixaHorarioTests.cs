using MedFacil.Domain.Medicos;

namespace MedFacil.Domain.Tests.Medicos;

public class FaixaHorarioTests
{
    [Fact]
    public void IniciosComDuracaoDividemAFaixa()
    {
        var faixa = FaixaHorario.Criar(new TimeOnly(8, 0), new TimeOnly(9, 0));

        Assert.Equal([new TimeOnly(8, 0), new TimeOnly(8, 30)], faixa.IniciosCom(TimeSpan.FromMinutes(30)));
    }

    [Fact]
    public void SobraMenorQueADuracaoNaoViraInicio()
    {
        var faixa = FaixaHorario.Criar(new TimeOnly(8, 0), new TimeOnly(8, 50));

        Assert.Equal([new TimeOnly(8, 0)], faixa.IniciosCom(TimeSpan.FromMinutes(30)));
    }
}
