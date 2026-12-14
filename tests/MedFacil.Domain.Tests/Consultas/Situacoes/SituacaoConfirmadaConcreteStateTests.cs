using MedFacil.Domain.Consultas;
using MedFacil.Domain.Consultas.Situacoes;

namespace MedFacil.Domain.Tests.Consultas.Situacoes;

public class SituacaoConfirmadaConcreteStateTests
{
    private readonly SituacaoConsultaState _confirmada = SituacoesConsulta.Confirmada;

    [Fact]
    public void CA11_ConfirmadaAoRealizarPassaARealizada()
    {
        Assert.Same(SituacoesConsulta.Realizada, _confirmada.Realizar());
    }

    [Fact]
    public void RN03_ConfirmadaNaoPodeSerConfirmadaDeNovo()
    {
        Assert.Throws<TransicaoSituacaoInvalidaException>(() => _confirmada.Confirmar());
    }

    [Fact]
    public void CA08_ConfirmadaAoRemarcarVoltaAAgendada()
    {
        Assert.Same(SituacoesConsulta.Agendada, _confirmada.Remarcar());
    }

    [Fact]
    public void RN03_ConfirmadaAoCancelarPassaACancelada()
    {
        Assert.Same(SituacoesConsulta.Cancelada, _confirmada.Cancelar());
    }

    [Fact]
    public void RN03_ConfirmadaAoRegistrarFaltaPassaAFalta()
    {
        Assert.Same(SituacoesConsulta.Falta, _confirmada.RegistrarFalta());
    }

    [Fact]
    public void RN16_ConfirmadaNaoPodeOriginarRetorno()
    {
        Assert.Throws<RetornoInvalidoException>(() => _confirmada.GarantirQuePodeOriginarRetorno());
    }
}
