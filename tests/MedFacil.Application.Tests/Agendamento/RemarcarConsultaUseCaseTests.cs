using MedFacil.Application.Agendamento;
using MedFacil.Domain.Common;
using MedFacil.Domain.Tests.Fakes;

namespace MedFacil.Application.Tests.Agendamento;

public class RemarcarConsultaUseCaseTests
{
    private static readonly DateTime TercaAsDez = new(2026, 12, 8, 10, 0, 0);

    private readonly CenarioAgendamento _cenario = new();

    [Fact]
    public async Task CA08_RemarcarSalvaNovoHorarioEmAgendada()
    {
        var consulta = _cenario.ConsultaDoMedico().Confirmada().Criar();
        _cenario.Consultas.Com(consulta);

        var resultado = await UseCase().Executar(new RemarcarConsultaInput(consulta.Id, TercaAsDez));

        Assert.Equal("Agendada", resultado.Situacao);
        Assert.Equal(TercaAsDez, resultado.Inicio);
        Assert.Equal(1, _cenario.Consultas.Atualizacoes);
    }

    [Fact]
    public async Task CA15_RemarcarCom10HorasSalvaFalta()
    {
        var consulta = _cenario.ConsultaDoMedico().Confirmada().Criar();
        _cenario.Consultas.Com(consulta);
        _cenario.Relogio.SetUtcNow(new DateTimeOffset(ConsultaBuilder.SegundaAsNove.AddHours(-10), TimeSpan.Zero));

        var resultado = await UseCase().Executar(new RemarcarConsultaInput(consulta.Id, TercaAsDez));

        Assert.Equal("Falta", resultado.Situacao);
        Assert.Equal(ConsultaBuilder.SegundaAsNove, resultado.Inicio);
        Assert.Equal(1, _cenario.Consultas.Atualizacoes);
    }

    [Fact]
    public async Task ConsultaInexistenteLancaEntidadeNaoEncontrada()
    {
        await Assert.ThrowsAsync<EntidadeNaoEncontradaException>(
            () => UseCase().Executar(new RemarcarConsultaInput(Guid.NewGuid(), TercaAsDez)));
    }

    private RemarcarConsultaUseCase UseCase() => new(_cenario.Remarcacao, _cenario.Consultas);
}
