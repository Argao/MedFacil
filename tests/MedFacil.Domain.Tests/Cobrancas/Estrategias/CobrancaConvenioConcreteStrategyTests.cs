using MedFacil.Domain.Cobrancas;
using MedFacil.Domain.Cobrancas.Estrategias;
using MedFacil.Domain.Common;
using MedFacil.Domain.Consultas;
using MedFacil.Domain.Convenios;
using MedFacil.Domain.Pacientes;
using MedFacil.Domain.Tests.Fakes;

namespace MedFacil.Domain.Tests.Cobrancas.Estrategias;

public class CobrancaConvenioConcreteStrategyTests
{
    private readonly Convenio _saudeMais = Convenio.Cadastrar("Saúde Mais", Dinheiro.Criar(150m));

    private readonly Paciente _paciente = PacienteDeTeste.Chamado("Diego Alves");

    [Fact]
    public async Task CA05_ConvenioAtivoCobraValorDoConvenio()
    {
        _paciente.ComCarteirinha(Carteirinha.Criar(_saudeMais.Id, "123456"));

        var cobranca = await Estrategia().Calcular(PorConvenio());

        Assert.Equal(new Cobranca(Dinheiro.Criar(150m), RegraCobranca.Convenio), cobranca);
    }

    [Fact]
    public async Task CA06_SemCarteirinhaEhRecusado() =>
        await Assert.ThrowsAsync<ConvenioInvalidoException>(() => Estrategia().Calcular(PorConvenio()));

    [Fact]
    public async Task CA07_ConvenioInativoEhRecusado()
    {
        _saudeMais.Desativar();
        _paciente.ComCarteirinha(Carteirinha.Criar(_saudeMais.Id, "123456"));

        await Assert.ThrowsAsync<ConvenioInvalidoException>(() => Estrategia().Calcular(PorConvenio()));
    }

    [Fact]
    public async Task ConvenioNaoCadastradoEhRecusado()
    {
        _paciente.ComCarteirinha(Carteirinha.Criar(Guid.NewGuid(), "123456"));

        await Assert.ThrowsAsync<ConvenioInvalidoException>(() => Estrategia().Calcular(PorConvenio()));
    }

    [Fact]
    public async Task SeAplicaComPedidoDeConvenio() => Assert.True(await Estrategia().SeAplicaA(PorConvenio()));

    [Fact]
    public async Task NaoSeAplicaSemPedidoDeConvenio() =>
        Assert.False(await Estrategia().SeAplicaA(new SolicitacaoCobranca(ConsultaDoPaciente(), PorConvenio: false)));

    private CobrancaConvenioConcreteStrategy Estrategia() =>
        new(new PacienteRepositoryFake().Com(_paciente), new ConvenioRepositoryFake().Com(_saudeMais));

    private SolicitacaoCobranca PorConvenio() => new(ConsultaDoPaciente(), PorConvenio: true);

    private Consulta ConsultaDoPaciente() => new ConsultaBuilder().DoPaciente(_paciente.Id).Realizada().Criar();
}
