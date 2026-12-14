using MedFacil.Application.Assistente;
using MedFacil.Domain.Assistente;
using MedFacil.Domain.Assistente.Comandos;
using MedFacil.Domain.Assistente.Services;
using MedFacil.Domain.Common;
using MedFacil.Domain.Consultas;
using MedFacil.Domain.Consultas.Situacoes;
using MedFacil.Domain.Tests.Fakes;

namespace MedFacil.Application.Tests.Assistente;

public class DesfazerAcaoUseCaseTests
{
    private readonly CenarioAssistente _cenario = new();

    private readonly ConversaAgendamentoRepositoryFake _conversas = new();

    [Fact]
    public async Task CA13_DesfazerConfirmacaoVoltaAAgendada()
    {
        var consulta = _cenario.Consulta(builder => builder);
        var input = await ConversaCom(_cenario.Confirmar, new ExecucaoComando(consulta.Id, CenarioAssistente.SextaAsOito));

        var acao = await UseCase().Executar(input);

        Assert.Same(SituacoesConsulta.Agendada, consulta.Situacao);
        Assert.Equal(CenarioAssistente.SextaAsOito, acao.DesfeitaEm);
        Assert.Equal(1, _conversas.Atualizacoes);
    }

    [Fact]
    public async Task CA14_DesfazerRemarcacaoVoltaAoHorarioAnterior()
    {
        var consulta = _cenario.Consulta(builder => builder);
        var execucao = new ExecucaoComando(consulta.Id, CenarioAssistente.SextaAsOito) { NovoInicio = CenarioAssistente.TercaAsDez };
        var input = await ConversaCom(_cenario.Remarcar, execucao);

        await UseCase().Executar(input);

        Assert.Equal(CenarioAssistente.SegundaAsNove, consulta.Periodo.Inicio);
    }

    [Fact]
    public async Task CA15_DesfazerCancelamentoCriaNovaConsultaAgendada()
    {
        var cancelada = _cenario.Consulta(builder => builder);
        var input = await ConversaCom(_cenario.Cancelar, new ExecucaoComando(cancelada.Id, CenarioAssistente.SextaAsOito));

        await UseCase().Executar(input);

        var nova = Assert.Single(_cenario.Consultas.Consultas, consulta => consulta.Id != cancelada.Id);
        Assert.Same(SituacoesConsulta.Agendada, nova.Situacao);
        Assert.Equal(CenarioAssistente.SegundaAsNove, nova.Periodo.Inicio);
    }

    [Fact]
    public async Task CA16_DesfazerDuasVezesEhRecusado()
    {
        var consulta = _cenario.Consulta(builder => builder);
        var input = await ConversaCom(_cenario.Confirmar, new ExecucaoComando(consulta.Id, CenarioAssistente.SextaAsOito));
        await UseCase().Executar(input);

        await Assert.ThrowsAsync<AcaoJaDesfeitaException>(() => UseCase().Executar(input));
    }

    [Fact]
    public async Task ConversaInexistenteLancaEntidadeNaoEncontrada() =>
        await Assert.ThrowsAsync<EntidadeNaoEncontradaException>(() =>
            UseCase().Executar(new DesfazerAcaoInput(Guid.NewGuid(), Guid.NewGuid())));

    private async Task<DesfazerAcaoInput> ConversaCom(IAgendaCommand comando, ExecucaoComando execucao)
    {
        var conversa = _cenario.ConversaSobre(await _cenario.Consultas.ObterOuFalhar(execucao.ConsultaId));
        var acao = await comando.Executar(execucao);
        conversa.Concluir(acao, "Feito.");
        _conversas.Com(conversa);
        return new DesfazerAcaoInput(conversa.Id, acao.Id);
    }

    private DesfazerAcaoUseCase UseCase() => new(_conversas, new DesfazimentoAcaoService(
        _cenario.Comandos,
        RelogioDeTeste.NaSextaAsOito()));
}
