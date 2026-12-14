using MedFacil.Domain.Consultas;
using MedFacil.Domain.Consultas.Situacoes;
using MedFacil.Domain.Tests.Fakes;

namespace MedFacil.Domain.Tests.Consultas;

public class ConsultaTests
{
    private static readonly DateTime SegundaAsNove = ConsultaBuilder.SegundaAsNove;

    private static readonly PeriodoConsulta TercaAsDez = PeriodoConsulta.Criar(new DateTime(2026, 12, 8, 10, 0, 0), TimeSpan.FromMinutes(30));

    [Fact]
    public void CA01_PrimeiraConsultaNasceAgendada()
    {
        var consulta = new ConsultaBuilder().Criar();

        Assert.Same(SituacoesConsulta.Agendada, consulta.Situacao);
        Assert.Equal(TipoConsulta.PrimeiraConsulta, consulta.Tipo);
        Assert.Null(consulta.ConsultaOrigemId);
    }

    [Fact]
    public void CA07_ConsultaAgendadaConfirmadaPassaAConfirmada()
    {
        var consulta = new ConsultaBuilder().Criar();

        consulta.Confirmar();

        Assert.Same(SituacoesConsulta.Confirmada, consulta.Situacao);
    }

    [Fact]
    public void CA11_RealizarAPropriaConsultaConfirmadaPassaARealizada()
    {
        var consulta = new ConsultaBuilder().Confirmada().Criar();

        consulta.Realizar(consulta.MedicoId);

        Assert.Same(SituacoesConsulta.Realizada, consulta.Situacao);
    }

    [Fact]
    public void CA06_RealizarConsultaDeOutroMedicoEhRecusado()
    {
        var consulta = new ConsultaBuilder().Confirmada().Criar();

        Assert.Throws<ConsultaDeOutroMedicoException>(() => consulta.Realizar(Guid.NewGuid()));
        Assert.Same(SituacoesConsulta.Confirmada, consulta.Situacao);
    }

    [Fact]
    public void CA13_ConsultaAgendadaNaoPodeSerRealizada()
    {
        var consulta = new ConsultaBuilder().Criar();

        Assert.Throws<TransicaoSituacaoInvalidaException>(() => consulta.Realizar(consulta.MedicoId));
        Assert.Same(SituacoesConsulta.Agendada, consulta.Situacao);
    }

    [Fact]
    public void CA12_ConsultaCanceladaNaoMudaDeSituacao()
    {
        var consulta = new ConsultaBuilder().Cancelada().Criar();

        Assert.Throws<TransicaoSituacaoInvalidaException>(() => consulta.Confirmar());
        Assert.Throws<TransicaoSituacaoInvalidaException>(() => consulta.Cancelar(DateTime.MinValue));
        Assert.Same(SituacoesConsulta.Cancelada, consulta.Situacao);
    }

    [Fact]
    public void CA12_ConsultaRealizadaNaoPodeSerRemarcada()
    {
        var consulta = new ConsultaBuilder().Realizada().Criar();

        Assert.Throws<TransicaoSituacaoInvalidaException>(() => consulta.Remarcar(TercaAsDez, DateTime.MinValue));
        Assert.Same(SituacoesConsulta.Realizada, consulta.Situacao);
        Assert.Equal(SegundaAsNove, consulta.Periodo.Inicio);
    }

    [Fact]
    public void RegistrarFaltaLevaAFalta()
    {
        var consulta = new ConsultaBuilder().Confirmada().Criar();

        consulta.RegistrarFalta();

        Assert.Same(SituacoesConsulta.Falta, consulta.Situacao);
    }

    [Fact]
    public void CA09_CancelarCom48HorasPassaACancelada()
    {
        var consulta = new ConsultaBuilder().Criar();

        consulta.Cancelar(SegundaAsNove.AddHours(-48));

        Assert.Same(SituacoesConsulta.Cancelada, consulta.Situacao);
    }

    [Fact]
    public void CA10_CancelarCom10HorasPassaAFalta()
    {
        var consulta = new ConsultaBuilder().Confirmada().Criar();

        consulta.Cancelar(SegundaAsNove.AddHours(-10));

        Assert.Same(SituacoesConsulta.Falta, consulta.Situacao);
    }

    [Fact]
    public void RN04_CancelarComExatamente24HorasPassaACancelada()
    {
        var consulta = new ConsultaBuilder().Criar();

        consulta.Cancelar(SegundaAsNove.AddHours(-24));

        Assert.Same(SituacoesConsulta.Cancelada, consulta.Situacao);
    }

    [Fact]
    public void CA08_RemarcarConfirmadaVoltaAAgendadaNoNovoHorario()
    {
        var consulta = new ConsultaBuilder().Confirmada().Criar();

        consulta.Remarcar(TercaAsDez, SegundaAsNove.AddHours(-48));

        Assert.Same(SituacoesConsulta.Agendada, consulta.Situacao);
        Assert.Equal(TercaAsDez, consulta.Periodo);
    }

    [Fact]
    public void CA15_RemarcarCom10HorasPassaAFaltaENaoMudaOHorario()
    {
        var consulta = new ConsultaBuilder().Confirmada().Criar();

        consulta.Remarcar(TercaAsDez, SegundaAsNove.AddHours(-10));

        Assert.Same(SituacoesConsulta.Falta, consulta.Situacao);
        Assert.Equal(SegundaAsNove, consulta.Periodo.Inicio);
    }

    [Fact]
    public void RN15_RemarcarParaOPassadoEhRecusado()
    {
        var consulta = new ConsultaBuilder().Criar();
        var agora = TercaAsDez.Inicio.AddHours(1);

        Assert.Throws<AgendamentoNoPassadoException>(() => consulta.Remarcar(TercaAsDez, agora));
        Assert.Equal(SegundaAsNove, consulta.Periodo.Inicio);
    }

    [Fact]
    public void CA06_RetornoDeConsultaNaoRealizadaEhRecusado()
    {
        var origem = new ConsultaBuilder().Confirmada().Criar();

        Assert.Throws<RetornoInvalidoException>(() => origem.AgendarRetorno(DadosDoRetorno(origem.PacienteId), TercaAsDez));
    }

    [Fact]
    public void CA06_RetornoDeOutroPacienteEhRecusado()
    {
        var origem = new ConsultaBuilder().Realizada().Criar();

        Assert.Throws<RetornoInvalidoException>(() => origem.AgendarRetorno(DadosDoRetorno(Guid.NewGuid()), TercaAsDez));
    }

    [Fact]
    public void RN16_RetornoDeConsultaRealizadaNasceAgendadaComOrigem()
    {
        var origem = new ConsultaBuilder().Realizada().Criar();

        var retorno = origem.AgendarRetorno(DadosDoRetorno(origem.PacienteId), TercaAsDez);

        Assert.Same(SituacoesConsulta.Agendada, retorno.Situacao);
        Assert.Equal(TipoConsulta.Retorno, retorno.Tipo);
        Assert.Equal(origem.Id, retorno.ConsultaOrigemId);
        Assert.Equal(TercaAsDez, retorno.Periodo);
    }

    [Fact]
    public void CA02_ConsultaAgendadaConflitaComPeriodoSobreposto()
    {
        var consulta = new ConsultaBuilder().Criar();
        var asNoveEQuinze = PeriodoConsulta.Criar(SegundaAsNove.AddMinutes(15), TimeSpan.FromMinutes(30));

        Assert.True(consulta.ConflitaCom(asNoveEQuinze));
    }

    [Fact]
    public void RN01_ConsultaNaoConflitaComPeriodoSeguinte()
    {
        var consulta = new ConsultaBuilder().Criar();
        var asNoveEMeia = PeriodoConsulta.Criar(SegundaAsNove.AddMinutes(30), TimeSpan.FromMinutes(30));

        Assert.False(consulta.ConflitaCom(asNoveEMeia));
    }

    [Fact]
    public void CA16_ConsultaCanceladaNaoConflita()
    {
        var consulta = new ConsultaBuilder().Cancelada().Criar();

        Assert.False(consulta.ConflitaCom(consulta.Periodo));
    }

    [Fact]
    public void RN01_ConsultaComFaltaNaoConflita()
    {
        var consulta = new ConsultaBuilder().ComFalta().Criar();

        Assert.False(consulta.ConflitaCom(consulta.Periodo));
    }

    private static DadosAgendamento DadosDoRetorno(Guid pacienteId) => new()
    {
        PacienteId = pacienteId,
        MedicoId = Guid.NewGuid(),
        Inicio = TercaAsDez.Inicio,
        Tipo = TipoConsulta.Retorno,
    };
}
