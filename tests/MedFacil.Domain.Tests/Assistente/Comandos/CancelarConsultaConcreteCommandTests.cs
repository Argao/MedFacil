using MedFacil.Domain.Assistente;
using MedFacil.Domain.Assistente.Comandos;
using MedFacil.Domain.Consultas;
using MedFacil.Domain.Consultas.Situacoes;

using MedFacil.Domain.Tests.Fakes;

namespace MedFacil.Domain.Tests.Assistente.Comandos;

public class CancelarConsultaConcreteCommandTests
{
    private readonly CenarioAssistente _cenario = new();

    [Fact]
    public async Task ExecutarCancela()
    {
        var consulta = _cenario.Consulta(builder => builder);

        var acao = await _cenario.Cancelar.Executar(new ExecucaoComando(consulta.Id, CenarioAssistente.SextaAsOito));

        Assert.Same(SituacoesConsulta.Cancelada, consulta.Situacao);
        Assert.Equal((TipoAcao.Cancelamento, CenarioAssistente.SegundaAsNove), (acao.Tipo, acao.InicioAnterior));
    }

    [Fact]
    public async Task CA15_DesfazerAgendaNovaConsultaNoMesmoHorario()
    {
        var cancelada = _cenario.Consulta(builder => builder);
        var acao = await _cenario.Cancelar.Executar(new ExecucaoComando(cancelada.Id, CenarioAssistente.SextaAsOito));

        await _cenario.Cancelar.Desfazer(acao, CenarioAssistente.SextaAsOito);

        var nova = Assert.Single(_cenario.Consultas.Consultas, consulta => consulta.Id != cancelada.Id);
        Assert.Same(SituacoesConsulta.Agendada, nova.Situacao);
        Assert.Equal((cancelada.PacienteId, cancelada.MedicoId, CenarioAssistente.SegundaAsNove), (nova.PacienteId, nova.MedicoId, nova.Periodo.Inicio));
        Assert.Same(SituacoesConsulta.Cancelada, cancelada.Situacao);
    }

    [Fact]
    public async Task DesfazerComHorarioOcupadoEhRecusado()
    {
        var cancelada = _cenario.Consulta(builder => builder);
        var acao = await _cenario.Cancelar.Executar(new ExecucaoComando(cancelada.Id, CenarioAssistente.SextaAsOito));
        _cenario.Consulta(builder => builder.DoPaciente(Guid.NewGuid()));

        await Assert.ThrowsAsync<HorarioIndisponivelException>(() => _cenario.Cancelar.Desfazer(acao, CenarioAssistente.SextaAsOito));
    }
}
