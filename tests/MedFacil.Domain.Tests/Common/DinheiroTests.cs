using MedFacil.Domain.Common;

namespace MedFacil.Domain.Tests.Common;

public class DinheiroTests
{
    [Fact]
    public void ValorNegativoEhRecusado() =>
        Assert.Throws<ValorNegativoException>(() => Dinheiro.Criar(-0.01m));

    [Fact]
    public void ValorEhArredondadoParaDuasCasas() => Assert.Equal(10.13m, Dinheiro.Criar(10.125m).Valor);

    [Fact]
    public void ZeroEhZero() => Assert.True(Dinheiro.Zero.EhZero);

    [Fact]
    public void ValorPositivoNaoEhZero() => Assert.False(Dinheiro.Criar(300m).EhZero);

    [Fact]
    public void DinheirosComOMesmoValorSaoIguais() => Assert.Equal(Dinheiro.Criar(150m), Dinheiro.Criar(150.00m));
}
