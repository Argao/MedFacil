using MedFacil.Domain.Assistente;
using MedFacil.Domain.Assistente.Comandos;
using MedFacil.Domain.Consultas.Situacoes;
using MedFacil.Domain.Tests.Fakes;

namespace MedFacil.Domain.Tests.Assistente.Comandos;

public class AgendaCommandInvokerTests
{
    private static readonly DateTime Agora = CenarioAssistente.SextaAsOito;

    private readonly CenarioAssistente _cenario = new();

    [Theory]
    [InlineData(TipoAcao.Confirmacao)]
    [InlineData(TipoAcao.Cancelamento)]
    [InlineData(TipoAcao.Remarcacao)]
    public async Task ExecutaOComandoDoTipo(TipoAcao tipo)
    {
        var consulta = _cenario.Consulta(builder => builder);
        var execucao = new ExecucaoComando(consulta.Id, Agora) { NovoInicio = CenarioAssistente.TercaAsDez };

        var acao = await _cenario.Comandos.Executar(tipo, execucao);

        Assert.Equal((tipo, consulta.Id), (acao.Tipo, acao.ConsultaId));
    }

    [Fact]
    public async Task RN14_DesfazAAcaoExecutada()
    {
        var consulta = _cenario.Consulta(builder => builder);
        var acao = await _cenario.Comandos.Executar(TipoAcao.Confirmacao, new ExecucaoComando(consulta.Id, Agora));

        await _cenario.Comandos.Desfazer(acao, Agora);

        Assert.Same(SituacoesConsulta.Agendada, consulta.Situacao);
    }

    [Theory]
    [InlineData(TipoAcao.OfertaHorarios)]
    [InlineData(TipoAcao.Encaminhamento)]
    public async Task RN14_OfertaEEncaminhamentoNaoPodemSerDesfeitos(TipoAcao tipo) =>
        await Assert.ThrowsAsync<AcaoNaoPodeSerDesfeitaException>(() =>
            _cenario.Comandos.Desfazer(new AcaoAssistente { Tipo = tipo, ExecutadaEm = Agora }, Agora));
}
