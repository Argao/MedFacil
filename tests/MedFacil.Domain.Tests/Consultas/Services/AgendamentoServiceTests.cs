using MedFacil.Domain.Consultas;
using MedFacil.Domain.Consultas.Factories;
using MedFacil.Domain.Consultas.Services;
using MedFacil.Domain.Consultas.Situacoes;
using MedFacil.Domain.Medicos;
using MedFacil.Domain.Tests.Fakes;

namespace MedFacil.Domain.Tests.Consultas.Services;

public class AgendamentoServiceTests
{
    private readonly Guid _pacienteId = Guid.NewGuid();

    private readonly Medico _medico = MedicoDeTeste.ComExpedientePadrao();

    private readonly ConsultaRepositoryFake _consultas = new();

    private readonly AgendamentoService _agendamento;

    public AgendamentoServiceTests()
    {
        var relogio = RelogioDeTeste.NaSextaAsOito();
        var disponibilidade = new DisponibilidadeAgendaService(new MedicoRepositoryFake().Com(_medico), _consultas);
        var factories = new ConsultaFactoryResolver(
            [new PrimeiraConsultaFactoryConcreteCreator(relogio, new PacienteRepositoryFake().Com(_pacienteId)), new RetornoFactoryConcreteCreator(relogio, _consultas)]);
        _agendamento = new AgendamentoService(disponibilidade, factories);
    }

    [Fact]
    public async Task CA01_AgendarEmHorarioLivreCriaConsultaAgendada()
    {
        var consulta = await _agendamento.Agendar(Dados(TipoConsulta.PrimeiraConsulta));

        Assert.Same(SituacoesConsulta.Agendada, consulta.Situacao);
        Assert.Equal(PeriodoConsulta.Criar(ConsultaBuilder.SegundaAsNove, _medico.DuracaoConsulta), consulta.Periodo);
        Assert.Equal(_medico.Id, consulta.MedicoId);
    }

    [Fact]
    public async Task AgendarRetornoUsaAFactoryDeRetorno()
    {
        var origem = new ConsultaBuilder().DoPaciente(_pacienteId).ComInicio(new DateTime(2026, 11, 30, 9, 0, 0)).Realizada().Criar();
        _consultas.Com(origem);

        var retorno = await _agendamento.Agendar(Dados(TipoConsulta.Retorno) with { ConsultaOrigemId = origem.Id });

        Assert.Equal(TipoConsulta.Retorno, retorno.Tipo);
        Assert.Equal(origem.Id, retorno.ConsultaOrigemId);
    }

    [Fact]
    public async Task CA02_AgendarEmHorarioOcupadoEhRecusado()
    {
        _consultas.Com(new ConsultaBuilder().DoMedico(_medico.Id).Criar());

        await Assert.ThrowsAsync<HorarioIndisponivelException>(() => _agendamento.Agendar(Dados(TipoConsulta.PrimeiraConsulta)));
    }

    private DadosAgendamento Dados(TipoConsulta tipo) => new()
    {
        PacienteId = _pacienteId,
        MedicoId = _medico.Id,
        Inicio = ConsultaBuilder.SegundaAsNove,
        Tipo = tipo,
    };
}
