using MedFacil.Domain.Cobrancas;
using MedFacil.Domain.Cobrancas.Estrategias;
using MedFacil.Domain.Common;
using MedFacil.Domain.Consultas;
using MedFacil.Domain.Tests.Fakes;

namespace MedFacil.Domain.Tests.Cobrancas.Estrategias;

public class CobrancaRetornoGratuitoConcreteStrategyTests
{
    private static readonly DateTime OrigemNaSegunda = ConsultaBuilder.SegundaAsNove;

    private readonly Consulta _origem = new ConsultaBuilder().ComInicio(OrigemNaSegunda).Realizada().Criar();

    [Fact]
    public async Task CA02_RetornoCom20DiasEhGratuito()
    {
        var estrategia = Estrategia();
        var solicitacao = Particular(RetornoDepoisDe(dias: 20));

        Assert.True(await estrategia.SeAplicaA(solicitacao));
        Assert.Equal(new Cobranca(Dinheiro.Zero, RegraCobranca.RetornoGratuito), await estrategia.Calcular(solicitacao));
    }

    [Fact]
    public async Task CA03_RetornoComExatamente30DiasEhGratuito() =>
        Assert.True(await Estrategia().SeAplicaA(Particular(RetornoDepoisDe(dias: 30))));

    [Fact]
    public async Task CA04_RetornoCom31DiasNaoSeAplica() =>
        Assert.False(await Estrategia().SeAplicaA(Particular(RetornoDepoisDe(dias: 31))));

    [Fact]
    public async Task PrimeiraConsultaNaoSeAplica() =>
        Assert.False(await Estrategia().SeAplicaA(Particular(new ConsultaBuilder().Realizada().Criar())));

    [Fact]
    public void TemAMaiorPrioridade() => Assert.Equal(1, Estrategia().Prioridade);

    private CobrancaRetornoGratuitoConcreteStrategy Estrategia() => new(new ConsultaRepositoryFake().Com(_origem));

    private Consulta RetornoDepoisDe(int dias) =>
        new ConsultaBuilder().RetornoDe(_origem).ComInicio(OrigemNaSegunda.AddDays(dias)).Realizada().Criar();

    private static SolicitacaoCobranca Particular(Consulta consulta) => new(consulta, PorConvenio: false);
}
