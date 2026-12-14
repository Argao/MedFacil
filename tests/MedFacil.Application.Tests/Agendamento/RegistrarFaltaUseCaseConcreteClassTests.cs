using MedFacil.Application.Agendamento;
using MedFacil.Domain.Common;

namespace MedFacil.Application.Tests.Agendamento;

public class RegistrarFaltaUseCaseConcreteClassTests
{
    private readonly CenarioAgendamento _cenario = new();

    [Fact]
    public async Task RegistrarFaltaSalvaFalta()
    {
        var consulta = _cenario.ConsultaDoMedico().Confirmada().Criar();
        _cenario.Consultas.Com(consulta);

        var resultado = await new RegistrarFaltaUseCaseConcreteClass(_cenario.Consultas).Executar(consulta.Id);

        Assert.Equal("Falta", resultado.Situacao);
        Assert.Equal(1, _cenario.Consultas.Atualizacoes);
    }

    [Fact]
    public async Task ConsultaInexistenteLancaEntidadeNaoEncontrada()
    {
        await Assert.ThrowsAsync<EntidadeNaoEncontradaException>(
            () => new RegistrarFaltaUseCaseConcreteClass(_cenario.Consultas).Executar(Guid.NewGuid()));
    }
}
