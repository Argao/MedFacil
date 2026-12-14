using MedFacil.Domain.Cobrancas;
using MedFacil.Domain.Cobrancas.Estrategias;
using MedFacil.Domain.Cobrancas.Services;
using MedFacil.Domain.Common;
using MedFacil.Domain.Convenios;
using MedFacil.Domain.Pacientes;
using MedFacil.Domain.Tests.Fakes;

namespace MedFacil.Domain.Tests.Cobrancas.Services;

public class CalculadoraCobrancaContextTests
{
    [Fact]
    public async Task UsaAPrimeiraEstrategiaQueSeAplicaPorPrioridade()
    {
        var naoSeAplica = new CobrancaStrategyFake(prioridade: 1, seAplica: false);
        var depois = new CobrancaStrategyFake(prioridade: 3, seAplica: true);
        var primeiraQueSeAplica = new CobrancaStrategyFake(prioridade: 2, seAplica: true);
        var calculadora = new CalculadoraCobrancaContext([depois, naoSeAplica, primeiraQueSeAplica]);

        var cobranca = await calculadora.Calcular(new SolicitacaoCobranca(new ConsultaBuilder().Realizada().Criar(), false));

        Assert.Equal(Dinheiro.Criar(2), cobranca.Valor);
        Assert.True(naoSeAplica.FoiConsultada);
        Assert.False(depois.FoiConsultada);
    }

    [Fact]
    public async Task CA02_RetornoGratuitoVenceOConvenio()
    {
        var saudeMais = Convenio.Cadastrar("Saúde Mais", Dinheiro.Criar(150m));
        var paciente = PacienteDeTeste.Chamado("Diego Alves");
        paciente.ComCarteirinha(Carteirinha.Criar(saudeMais.Id, "123456"));
        var origem = new ConsultaBuilder().DoPaciente(paciente.Id).Realizada().Criar();
        var retorno = new ConsultaBuilder().RetornoDe(origem).ComInicio(ConsultaBuilder.SegundaAsNove.AddDays(20)).Realizada().Criar();
        var calculadora = new CalculadoraCobrancaContext(
        [
            new CobrancaConvenioConcreteStrategy(new PacienteRepositoryFake().Com(paciente), new ConvenioRepositoryFake().Com(saudeMais)),
            new CobrancaRetornoGratuitoConcreteStrategy(new ConsultaRepositoryFake().Com(origem)),
        ]);

        var cobranca = await calculadora.Calcular(new SolicitacaoCobranca(retorno, PorConvenio: true));

        Assert.Equal(RegraCobranca.RetornoGratuito, cobranca.Regra);
    }
}
