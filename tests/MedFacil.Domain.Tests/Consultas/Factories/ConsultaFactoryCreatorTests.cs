using MedFacil.Domain.Common;
using MedFacil.Domain.Consultas;
using MedFacil.Domain.Consultas.Factories;
using MedFacil.Domain.Consultas.Situacoes;
using MedFacil.Domain.Tests.Fakes;

namespace MedFacil.Domain.Tests.Consultas.Factories;

public class ConsultaFactoryCreatorTests
{
    private static readonly PeriodoConsulta SegundaAsNove =
        PeriodoConsulta.Criar(ConsultaBuilder.SegundaAsNove, TimeSpan.FromMinutes(30));

    private readonly Guid _pacienteId = Guid.NewGuid();

    private readonly PacienteRepositoryFake _pacientes = new();

    private readonly ConsultaRepositoryFake _consultas = new();

    public ConsultaFactoryCreatorTests() => _pacientes.Com(_pacienteId);

    [Fact]
    public async Task CA01_PrimeiraConsultaDePacienteCadastradoNasceAgendada()
    {
        var factory = new PrimeiraConsultaFactoryConcreteCreator(RelogioDeTeste.NaSextaAsOito(), _pacientes);

        var consulta = await factory.Criar(Dados(_pacienteId), SegundaAsNove);

        Assert.Same(SituacoesConsulta.Agendada, consulta.Situacao);
        Assert.Equal(TipoConsulta.PrimeiraConsulta, consulta.Tipo);
        Assert.Equal(_pacienteId, consulta.PacienteId);
    }

    [Fact]
    public async Task CA04_PrimeiraConsultaDePacienteNaoCadastradoEhRecusada()
    {
        var factory = new PrimeiraConsultaFactoryConcreteCreator(RelogioDeTeste.NaSextaAsOito(), _pacientes);

        await Assert.ThrowsAsync<EntidadeNaoEncontradaException>(() => factory.Criar(Dados(Guid.NewGuid()), SegundaAsNove));
    }

    [Fact]
    public async Task CA05_PrimeiraConsultaNoPassadoEhRecusada()
    {
        var factory = new PrimeiraConsultaFactoryConcreteCreator(RelogioDeTeste.Em(ConsultaBuilder.SegundaAsNove.AddHours(1)), _pacientes);

        await Assert.ThrowsAsync<AgendamentoNoPassadoException>(() => factory.Criar(Dados(_pacienteId), SegundaAsNove));
    }

    [Fact]
    public async Task CA05_RetornoNoPassadoEhRecusado()
    {
        var origem = new ConsultaBuilder().DoPaciente(_pacienteId).Realizada().Criar();
        var factory = new RetornoFactoryConcreteCreator(RelogioDeTeste.Em(ConsultaBuilder.SegundaAsNove.AddHours(1)), _consultas.Com(origem));

        await Assert.ThrowsAsync<AgendamentoNoPassadoException>(() => factory.Criar(DadosRetorno(origem.Id), SegundaAsNove));
    }

    [Fact]
    public async Task CA06_RetornoSemConsultaDeOrigemEhRecusado()
    {
        var factory = new RetornoFactoryConcreteCreator(RelogioDeTeste.NaSextaAsOito(), _consultas);

        await Assert.ThrowsAsync<RetornoInvalidoException>(() => factory.Criar(DadosRetorno(null), SegundaAsNove));
    }

    [Fact]
    public async Task CA06_RetornoComOrigemInexistenteEhRecusado()
    {
        var factory = new RetornoFactoryConcreteCreator(RelogioDeTeste.NaSextaAsOito(), _consultas);

        await Assert.ThrowsAsync<RetornoInvalidoException>(() => factory.Criar(DadosRetorno(Guid.NewGuid()), SegundaAsNove));
    }

    [Fact]
    public async Task CA06_RetornoDeOrigemNaoRealizadaEhRecusado()
    {
        var origem = new ConsultaBuilder().DoPaciente(_pacienteId).Confirmada().Criar();
        var factory = new RetornoFactoryConcreteCreator(RelogioDeTeste.NaSextaAsOito(), _consultas.Com(origem));

        await Assert.ThrowsAsync<RetornoInvalidoException>(() => factory.Criar(DadosRetorno(origem.Id), SegundaAsNove));
    }

    [Fact]
    public async Task RetornoValidoEhCriadoComTipoRetorno()
    {
        var origem = new ConsultaBuilder().DoPaciente(_pacienteId).Realizada().Criar();
        var factory = new RetornoFactoryConcreteCreator(RelogioDeTeste.NaSextaAsOito(), _consultas.Com(origem));

        var retorno = await factory.Criar(DadosRetorno(origem.Id), SegundaAsNove);

        Assert.Equal(TipoConsulta.Retorno, retorno.Tipo);
        Assert.Equal(origem.Id, retorno.ConsultaOrigemId);
    }

    [Theory]
    [InlineData(TipoConsulta.PrimeiraConsulta, typeof(PrimeiraConsultaFactoryConcreteCreator))]
    [InlineData(TipoConsulta.Retorno, typeof(RetornoFactoryConcreteCreator))]
    public void ConsultaFactoryResolverDevolveAFactoryDoTipo(TipoConsulta tipo, Type tipoDaFactory)
    {
        var relogio = RelogioDeTeste.NaSextaAsOito();
        var resolver = new ConsultaFactoryResolver(
            [new PrimeiraConsultaFactoryConcreteCreator(relogio, _pacientes), new RetornoFactoryConcreteCreator(relogio, _consultas)]);

        Assert.IsType(tipoDaFactory, resolver.Para(tipo));
    }

    private static DadosAgendamento Dados(Guid pacienteId) => new()
    {
        PacienteId = pacienteId,
        MedicoId = Guid.NewGuid(),
        Inicio = ConsultaBuilder.SegundaAsNove,
        Tipo = TipoConsulta.PrimeiraConsulta,
    };

    private DadosAgendamento DadosRetorno(Guid? consultaOrigemId) => new()
    {
        PacienteId = _pacienteId,
        MedicoId = Guid.NewGuid(),
        Inicio = ConsultaBuilder.SegundaAsNove,
        Tipo = TipoConsulta.Retorno,
        ConsultaOrigemId = consultaOrigemId,
    };
}
