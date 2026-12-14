using MedFacil.Domain.Cobrancas;
using MedFacil.Domain.Cobrancas.Estrategias;
using MedFacil.Domain.Common;
using MedFacil.Domain.Tests.Fakes;

namespace MedFacil.Domain.Tests.Cobrancas.Estrategias;

public class CobrancaParticularConcreteStrategyTests
{
    [Fact]
    public async Task CA01_ParticularCobraValorDeTabelaDoMedico()
    {
        var medico = MedicoDeTeste.ComExpedientePadrao();
        var consulta = new ConsultaBuilder().DoMedico(medico.Id).Realizada().Criar();

        var cobranca = await new CobrancaParticularConcreteStrategy(new MedicoRepositoryFake().Com(medico))
            .Calcular(new SolicitacaoCobranca(consulta, PorConvenio: false));

        Assert.Equal(new Cobranca(Dinheiro.Criar(300m), RegraCobranca.Particular), cobranca);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task SempreSeAplica(bool porConvenio)
    {
        var solicitacao = new SolicitacaoCobranca(new ConsultaBuilder().Realizada().Criar(), porConvenio);

        Assert.True(await new CobrancaParticularConcreteStrategy(new MedicoRepositoryFake()).SeAplicaA(solicitacao));
    }

    [Fact]
    public void TemAMenorPrioridade() => Assert.Equal(3, new CobrancaParticularConcreteStrategy(new MedicoRepositoryFake()).Prioridade);
}
