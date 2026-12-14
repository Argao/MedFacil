using MedFacil.Domain.Consultas;
using MedFacil.Domain.Consultas.Situacoes;

namespace MedFacil.Domain.Tests.Consultas.Situacoes;

public class SituacaoAgendadaConcreteStateTests
{
    private readonly SituacaoConsultaState _agendada = SituacoesConsulta.Agendada;

    [Fact]
    public void CA07_AgendadaAoConfirmarPassaAConfirmada()
    {
        Assert.Same(SituacoesConsulta.Confirmada, _agendada.Confirmar());
    }

    [Fact]
    public void CA13_AgendadaNaoPodeSerRealizada()
    {
        Assert.Throws<TransicaoSituacaoInvalidaException>(() => _agendada.Realizar());
    }

    [Fact]
    public void RN03_AgendadaAoRemarcarContinuaAgendada()
    {
        Assert.Same(SituacoesConsulta.Agendada, _agendada.Remarcar());
    }

    [Fact]
    public void RN03_AgendadaAoCancelarPassaACancelada()
    {
        Assert.Same(SituacoesConsulta.Cancelada, _agendada.Cancelar());
    }

    [Fact]
    public void RN03_AgendadaAoRegistrarFaltaPassaAFalta()
    {
        Assert.Same(SituacoesConsulta.Falta, _agendada.RegistrarFalta());
    }

    [Fact]
    public void RN16_AgendadaNaoPodeOriginarRetorno()
    {
        Assert.Throws<RetornoInvalidoException>(() => _agendada.GarantirQuePodeOriginarRetorno());
    }
}
