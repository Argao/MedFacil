using MedFacil.Domain.Cobrancas;
using MedFacil.Domain.Cobrancas.Estrategias;
using MedFacil.Domain.Cobrancas.Services;
using MedFacil.Domain.Common;
using MedFacil.Domain.Consultas;
using MedFacil.Domain.Tests.Fakes;

namespace MedFacil.Domain.Tests.Cobrancas.Services;

public class CobrancaServiceTests
{
    private readonly ConsultaRepositoryFake _consultas = new();

    private readonly MedicoRepositoryFake _medicos = new();

    [Fact]
    public async Task CA01_CalculaCobrancaDaConsultaRealizada()
    {
        var medico = MedicoDeTeste.ComExpedientePadrao();
        _medicos.Com(medico);
        var consulta = Com(new ConsultaBuilder().DoMedico(medico.Id).Realizada().Criar());

        var cobranca = await Servico().CalcularPara(new PedidoCobranca(consulta.Id, PorConvenio: false));

        Assert.Equal(new Cobranca(Dinheiro.Criar(300m), RegraCobranca.Particular), cobranca);
    }

    [Fact]
    public async Task CA08_ConsultaNaoRealizadaEhRecusada()
    {
        var consulta = Com(new ConsultaBuilder().Confirmada().Criar());

        await Assert.ThrowsAsync<CobrancaNaoPermitidaException>(() =>
            Servico().CalcularPara(new PedidoCobranca(consulta.Id, PorConvenio: false)));
    }

    [Fact]
    public async Task ConsultaInexistenteLancaEntidadeNaoEncontrada() =>
        await Assert.ThrowsAsync<EntidadeNaoEncontradaException>(() =>
            Servico().CalcularPara(new PedidoCobranca(Guid.NewGuid(), PorConvenio: false)));

    private Consulta Com(Consulta consulta)
    {
        _consultas.Com(consulta);
        return consulta;
    }

    private CobrancaService Servico() =>
        new(new CalculadoraCobrancaContext([new CobrancaRetornoGratuitoConcreteStrategy(_consultas), new CobrancaParticularConcreteStrategy(_medicos)]), _consultas);
}
