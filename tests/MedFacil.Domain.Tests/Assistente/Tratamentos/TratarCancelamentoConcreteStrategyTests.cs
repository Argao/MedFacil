using MedFacil.Domain.Assistente;
using MedFacil.Domain.Assistente.Etapas;
using MedFacil.Domain.Assistente.IA;
using MedFacil.Domain.Assistente.Tratamentos;
using MedFacil.Domain.Consultas.Situacoes;

using MedFacil.Domain.Tests.Fakes;

namespace MedFacil.Domain.Tests.Assistente.Tratamentos;

public class TratarCancelamentoConcreteStrategyTests
{
    private static readonly InterpretacaoMensagem Cancelar = new(IntencaoPaciente.Cancelar, null);

    private readonly CenarioAssistente _cenario = new();

    [Fact]
    public async Task CA02_CancelaComTresDiasDeAntecedencia()
    {
        var consulta = _cenario.Consulta(builder => builder);
        var conversa = _cenario.ConversaSobre(consulta);

        await new TratarCancelamentoConcreteStrategy(_cenario.Comandos).Tratar(_cenario.Atendimento(conversa, Cancelar));

        Assert.Same(SituacoesConsulta.Cancelada, consulta.Situacao);
        Assert.Same(EtapasConversa.Encerrada, conversa.Etapa);
        Assert.Equal(TipoAcao.Cancelamento, Assert.Single(conversa.Acoes).Tipo);
    }

    [Fact]
    public async Task CA03_ComDezHorasNaoCancela()
    {
        var consulta = _cenario.Consulta(builder => builder.ComInicio(CenarioAssistente.SextaAsOito.AddHours(10)));
        var conversa = _cenario.ConversaSobre(consulta);

        await Assert.ThrowsAsync<ForaDoPrazoDaAssistenteException>(() =>
            new TratarCancelamentoConcreteStrategy(_cenario.Comandos).Tratar(_cenario.Atendimento(conversa, Cancelar)));

        Assert.Same(SituacoesConsulta.Agendada, consulta.Situacao);
    }
}
