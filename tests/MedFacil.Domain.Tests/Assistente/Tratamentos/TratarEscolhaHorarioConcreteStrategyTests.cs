using MedFacil.Domain.Assistente;
using MedFacil.Domain.Assistente.Etapas;
using MedFacil.Domain.Assistente.IA;
using MedFacil.Domain.Assistente.Tratamentos;
using MedFacil.Domain.Consultas;

using MedFacil.Domain.Tests.Fakes;

namespace MedFacil.Domain.Tests.Assistente.Tratamentos;

public class TratarEscolhaHorarioConcreteStrategyTests
{
    private static readonly DateTime Sexta = CenarioAssistente.SextaAsOito;

    private static readonly InterpretacaoMensagem EscolheOSegundo = new(IntencaoPaciente.EscolherHorario, 2);

    private readonly CenarioAssistente _cenario = new();

    [Fact]
    public async Task CA05_RemarcaParaOEscolhido()
    {
        var consulta = _cenario.Consulta(builder => builder);
        var conversa = ComHorariosOferecidos(consulta);

        await new TratarEscolhaHorarioConcreteStrategy(_cenario.Comandos).Tratar(_cenario.Atendimento(conversa, EscolheOSegundo));

        Assert.Equal(Sexta.AddHours(1), consulta.Periodo.Inicio);
        Assert.Same(EtapasConversa.Encerrada, conversa.Etapa);
        var remarcacao = Assert.Single(conversa.Acoes, acao => acao.Tipo == TipoAcao.Remarcacao);
        Assert.Equal((CenarioAssistente.SegundaAsNove, Sexta.AddHours(1)), (remarcacao.InicioAnterior, remarcacao.InicioNovo));
    }

    [Fact]
    public async Task CA06_HorarioOcupadoNaoRemarca()
    {
        var consulta = _cenario.Consulta(builder => builder);
        var conversa = ComHorariosOferecidos(consulta);
        _cenario.Consulta(builder => builder.DoPaciente(Guid.NewGuid()).ComInicio(Sexta.AddHours(1)));

        await Assert.ThrowsAsync<HorarioIndisponivelException>(() =>
            new TratarEscolhaHorarioConcreteStrategy(_cenario.Comandos).Tratar(_cenario.Atendimento(conversa, EscolheOSegundo)));

        Assert.Equal(CenarioAssistente.SegundaAsNove, consulta.Periodo.Inicio);
    }

    private ConversaAgendamento ComHorariosOferecidos(Consulta consulta)
    {
        var conversa = _cenario.ConversaSobre(consulta);
        conversa.OferecerHorarios([Sexta.AddMinutes(30), Sexta.AddHours(1), Sexta.AddMinutes(90)], Sexta);
        return conversa;
    }
}
