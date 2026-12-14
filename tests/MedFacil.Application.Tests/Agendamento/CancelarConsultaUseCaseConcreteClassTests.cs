using MedFacil.Application.Agendamento;
using MedFacil.Domain.Common;
using MedFacil.Domain.Tests.Fakes;

namespace MedFacil.Application.Tests.Agendamento;

public class CancelarConsultaUseCaseConcreteClassTests
{
    private readonly CenarioAgendamento _cenario = new();

    [Fact]
    public async Task CA09_CancelarCom48HorasSalvaCancelada()
    {
        var resultado = await CancelarComAntecedencia(TimeSpan.FromHours(48));

        Assert.Equal("Cancelada", resultado.Situacao);
        Assert.Equal(1, _cenario.Consultas.Atualizacoes);
    }

    [Fact]
    public async Task CA10_CancelarCom10HorasSalvaFalta()
    {
        var resultado = await CancelarComAntecedencia(TimeSpan.FromHours(10));

        Assert.Equal("Falta", resultado.Situacao);
        Assert.Equal(1, _cenario.Consultas.Atualizacoes);
    }

    [Fact]
    public async Task ConsultaInexistenteLancaEntidadeNaoEncontrada()
    {
        await Assert.ThrowsAsync<EntidadeNaoEncontradaException>(
            () => new CancelarConsultaUseCaseConcreteClass(_cenario.Consultas, _cenario.Relogio).Executar(Guid.NewGuid()));
    }

    private async Task<ConsultaOutput> CancelarComAntecedencia(TimeSpan antecedencia)
    {
        var consulta = _cenario.ConsultaDoMedico().Criar();
        _cenario.Consultas.Com(consulta);
        _cenario.Relogio.SetUtcNow(new DateTimeOffset(ConsultaBuilder.SegundaAsNove - antecedencia, TimeSpan.Zero));
        return await new CancelarConsultaUseCaseConcreteClass(_cenario.Consultas, _cenario.Relogio).Executar(consulta.Id);
    }
}
