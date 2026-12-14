using MedFacil.Application.Agendamento;
using MedFacil.Domain.Common;

namespace MedFacil.Application.Tests.Agendamento;

public class ConfirmarConsultaUseCaseConcreteClassTests
{
    private readonly CenarioAgendamento _cenario = new();

    [Fact]
    public async Task CA07_ConfirmarSalvaConsultaConfirmada()
    {
        var consulta = _cenario.ConsultaDoMedico().Criar();
        _cenario.Consultas.Com(consulta);

        var resultado = await new ConfirmarConsultaUseCaseConcreteClass(_cenario.Consultas).Executar(consulta.Id);

        Assert.Equal("Confirmada", resultado.Situacao);
        Assert.Equal(1, _cenario.Consultas.Atualizacoes);
    }

    [Fact]
    public async Task ConsultaInexistenteLancaEntidadeNaoEncontrada()
    {
        await Assert.ThrowsAsync<EntidadeNaoEncontradaException>(
            () => new ConfirmarConsultaUseCaseConcreteClass(_cenario.Consultas).Executar(Guid.NewGuid()));
    }
}
