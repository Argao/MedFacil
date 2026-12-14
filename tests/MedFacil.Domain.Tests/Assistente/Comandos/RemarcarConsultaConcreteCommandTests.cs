using MedFacil.Domain.Assistente;
using MedFacil.Domain.Assistente.Comandos;

using MedFacil.Domain.Tests.Fakes;

namespace MedFacil.Domain.Tests.Assistente.Comandos;

public class RemarcarConsultaConcreteCommandTests
{
    private readonly CenarioAssistente _cenario = new();

    [Fact]
    public async Task CA05_ExecutarRemarcaEGuardaHorarioAnterior()
    {
        var consulta = _cenario.Consulta(builder => builder);

        var acao = await Remarcar(consulta.Id);

        Assert.Equal(CenarioAssistente.TercaAsDez, consulta.Periodo.Inicio);
        Assert.Equal(TipoAcao.Remarcacao, acao.Tipo);
        Assert.Equal((CenarioAssistente.SegundaAsNove, CenarioAssistente.TercaAsDez), (acao.InicioAnterior, acao.InicioNovo));
    }

    [Fact]
    public async Task CA14_DesfazerVoltaAoHorarioAnterior()
    {
        var consulta = _cenario.Consulta(builder => builder);
        var acao = await Remarcar(consulta.Id);

        await _cenario.Remarcar.Desfazer(acao, CenarioAssistente.SextaAsOito);

        Assert.Equal(CenarioAssistente.SegundaAsNove, consulta.Periodo.Inicio);
    }

    [Fact]
    public async Task DesfazerComMenosDeVinteEQuatroHorasEhRecusado()
    {
        var consulta = _cenario.Consulta(builder => builder);
        var acao = await Remarcar(consulta.Id);

        await Assert.ThrowsAsync<AcaoNaoPodeSerDesfeitaException>(() =>
            _cenario.Remarcar.Desfazer(acao, CenarioAssistente.TercaAsDez.AddHours(-10)));
        Assert.Equal(CenarioAssistente.TercaAsDez, consulta.Periodo.Inicio);
    }

    private Task<AcaoAssistente> Remarcar(Guid consultaId) =>
        _cenario.Remarcar.Executar(new ExecucaoComando(consultaId, CenarioAssistente.SextaAsOito) { NovoInicio = CenarioAssistente.TercaAsDez });
}
