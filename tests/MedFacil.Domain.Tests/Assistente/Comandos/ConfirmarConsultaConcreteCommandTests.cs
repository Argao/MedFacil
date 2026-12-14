using MedFacil.Domain.Assistente;
using MedFacil.Domain.Assistente.Comandos;
using MedFacil.Domain.Consultas.Situacoes;

using MedFacil.Domain.Tests.Fakes;

namespace MedFacil.Domain.Tests.Assistente.Comandos;

public class ConfirmarConsultaConcreteCommandTests
{
    private readonly CenarioAssistente _cenario = new();

    [Fact]
    public async Task ExecutarConfirmaERegistraAcao()
    {
        var consulta = _cenario.Consulta(builder => builder);

        var acao = await _cenario.Confirmar.Executar(new ExecucaoComando(consulta.Id, CenarioAssistente.SextaAsOito));

        Assert.Same(SituacoesConsulta.Confirmada, consulta.Situacao);
        Assert.Equal((TipoAcao.Confirmacao, consulta.Id, CenarioAssistente.SextaAsOito), (acao.Tipo, acao.ConsultaId, acao.ExecutadaEm));
        Assert.Equal(1, _cenario.Consultas.Atualizacoes);
    }

    [Fact]
    public async Task CA13_DesfazerVoltaAAgendada()
    {
        var consulta = _cenario.Consulta(builder => builder);
        var acao = await _cenario.Confirmar.Executar(new ExecucaoComando(consulta.Id, CenarioAssistente.SextaAsOito));

        await _cenario.Confirmar.Desfazer(acao, CenarioAssistente.SextaAsOito);

        Assert.Same(SituacoesConsulta.Agendada, consulta.Situacao);
        Assert.Equal(2, _cenario.Consultas.Atualizacoes);
    }
}
