using MedFacil.Domain.Assistente;
using MedFacil.Domain.Assistente.Etapas;
using MedFacil.Domain.Assistente.IA;
using MedFacil.Domain.Assistente.Tratamentos;
using MedFacil.Domain.Medicos;

using MedFacil.Domain.Tests.Fakes;

namespace MedFacil.Domain.Tests.Assistente.Tratamentos;

public class TratarRemarcacaoConcreteStrategyTests
{
    private static readonly InterpretacaoMensagem Remarcar = new(IntencaoPaciente.Remarcar, null);

    [Fact]
    public async Task CA04_OfereceHorariosEAguardaEscolha()
    {
        var cenario = new CenarioAssistente();
        var conversa = cenario.ConversaSobre(cenario.Consulta(builder => builder));

        await new TratarRemarcacaoConcreteStrategy(cenario.HorariosLivres).Tratar(cenario.Atendimento(conversa, Remarcar));

        var sexta = CenarioAssistente.SextaAsOito;
        Assert.Same(EtapasConversa.AguardandoEscolha, conversa.Etapa);
        Assert.Equal([sexta.AddMinutes(30), sexta.AddHours(1), sexta.AddMinutes(90)], conversa.HorariosOferecidos.Select(horario => horario.Inicio));
        Assert.Contains("1) 04/12/2026 às 08:30", Assert.Single(conversa.Mensagens).Texto);
    }

    [Fact]
    public async Task SemHorariosLivresEhRecusado()
    {
        var sextaCedo = HorarioAtendimento.Criar(DayOfWeek.Friday, FaixaHorario.Criar(new TimeOnly(7, 0), new TimeOnly(7, 30)));
        var cenario = new CenarioAssistente { Medico = MedicoDeTeste.ComHorarios(sextaCedo) };
        cenario.Consulta(builder => builder.ComInicio(new DateTime(2026, 12, 11, 7, 0, 0)));
        var conversa = cenario.ConversaSobre(cenario.Consulta(builder => builder));

        await Assert.ThrowsAsync<SemHorariosLivresException>(() =>
            new TratarRemarcacaoConcreteStrategy(cenario.HorariosLivres).Tratar(cenario.Atendimento(conversa, Remarcar)));
    }

    [Fact]
    public async Task RN26_ComDezHorasNaoOfereceHorarios()
    {
        var cenario = new CenarioAssistente();
        var conversa = cenario.ConversaSobre(cenario.Consulta(builder => builder.ComInicio(CenarioAssistente.SextaAsOito.AddHours(10))));

        await Assert.ThrowsAsync<ForaDoPrazoDaAssistenteException>(() =>
            new TratarRemarcacaoConcreteStrategy(cenario.HorariosLivres).Tratar(cenario.Atendimento(conversa, Remarcar)));
    }
}
