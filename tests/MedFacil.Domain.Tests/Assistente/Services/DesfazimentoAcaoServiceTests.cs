using MedFacil.Domain.Assistente;
using MedFacil.Domain.Assistente.Comandos;
using MedFacil.Domain.Assistente.Services;
using MedFacil.Domain.Common;
using MedFacil.Domain.Consultas;
using MedFacil.Domain.Consultas.Situacoes;
using MedFacil.Domain.Tests.Fakes;

namespace MedFacil.Domain.Tests.Assistente.Services;

public class DesfazimentoAcaoServiceTests
{
    private readonly CenarioAssistente _cenario = new();

    [Fact]
    public async Task CA13_DesfazChamaOComandoEMarcaAAcao()
    {
        var (conversa, consulta, acao) = await ConversaComConfirmacao();

        var desfeita = await Servico().Desfazer(new DesfazimentoAcao(conversa, acao.Id));

        Assert.Same(SituacoesConsulta.Agendada, consulta.Situacao);
        Assert.Equal(CenarioAssistente.SextaAsOito, desfeita.DesfeitaEm);
        Assert.True(Assert.Single(conversa.Acoes).FoiDesfeita);
    }

    [Fact]
    public async Task CA16_AcaoJaDesfeitaEhRecusada()
    {
        var (conversa, consulta, acao) = await ConversaComConfirmacao();
        await Servico().Desfazer(new DesfazimentoAcao(conversa, acao.Id));

        await Assert.ThrowsAsync<AcaoJaDesfeitaException>(() => Servico().Desfazer(new DesfazimentoAcao(conversa, acao.Id)));
        Assert.Same(SituacoesConsulta.Agendada, consulta.Situacao);
    }

    [Fact]
    public async Task AcaoInexistenteLancaEntidadeNaoEncontrada()
    {
        var (conversa, _, _) = await ConversaComConfirmacao();

        await Assert.ThrowsAsync<EntidadeNaoEncontradaException>(() => Servico().Desfazer(new DesfazimentoAcao(conversa, Guid.NewGuid())));
    }

    private async Task<(ConversaAgendamento Conversa, Consulta Consulta, AcaoAssistente Acao)> ConversaComConfirmacao()
    {
        var consulta = _cenario.Consulta(builder => builder);
        var conversa = _cenario.ConversaSobre(consulta);
        var acao = await _cenario.Confirmar.Executar(new ExecucaoComando(consulta.Id, CenarioAssistente.SextaAsOito));
        conversa.Concluir(acao, "Consulta confirmada.");
        return (conversa, consulta, acao);
    }

    private DesfazimentoAcaoService Servico() =>
        new(_cenario.Comandos, RelogioDeTeste.NaSextaAsOito());
}
