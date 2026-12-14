using MedFacil.Application.Agendamento;
using MedFacil.Domain.Tests.Fakes;
using MedFacil.Domain.Common;
using MedFacil.Domain.Consultas;
using MedFacil.Domain.Usuarios;

namespace MedFacil.Application.Tests.Agendamento;

public class RealizarConsultaUseCaseConcreteClassTests
{
    private readonly CenarioAgendamento _cenario = new();

    [Fact]
    public async Task CA11_RealizarSalvaRealizada()
    {
        var consulta = _cenario.ConsultaDoMedico().Confirmada().Criar();
        _cenario.Consultas.Com(consulta);

        var resultado = await UseCase(_cenario.Medico.Id).Executar(consulta.Id);

        Assert.Equal("Realizada", resultado.Situacao);
        Assert.Equal(1, _cenario.Consultas.Atualizacoes);
    }

    [Fact]
    public async Task CA13_RealizarAgendadaEhRecusado()
    {
        var consulta = _cenario.ConsultaDoMedico().Criar();
        _cenario.Consultas.Com(consulta);

        await Assert.ThrowsAsync<TransicaoSituacaoInvalidaException>(
            () => UseCase(_cenario.Medico.Id).Executar(consulta.Id));
        Assert.Equal(0, _cenario.Consultas.Atualizacoes);
    }

    [Fact]
    public async Task ConsultaInexistenteLancaEntidadeNaoEncontrada()
    {
        await Assert.ThrowsAsync<EntidadeNaoEncontradaException>(
            () => UseCase(_cenario.Medico.Id).Executar(Guid.NewGuid()));
    }

    [Fact]
    public async Task CA06_UsaOMedicoAutenticado()
    {
        var consulta = _cenario.ConsultaDoMedico().Confirmada().Criar();
        _cenario.Consultas.Com(consulta);

        await Assert.ThrowsAsync<ConsultaDeOutroMedicoException>(() => UseCase(Guid.NewGuid()).Executar(consulta.Id));
        Assert.Equal(0, _cenario.Consultas.Atualizacoes);
    }

    [Fact]
    public async Task UsuarioSemMedicoVinculadoEhRecusado()
    {
        var consulta = _cenario.ConsultaDoMedico().Confirmada().Criar();
        _cenario.Consultas.Com(consulta);

        await Assert.ThrowsAsync<AcessoNegadoException>(() =>
            new RealizarConsultaUseCaseConcreteClass(_cenario.Consultas, new UsuarioAtualFake(medicoId: null)).Executar(consulta.Id));
    }

    private RealizarConsultaUseCaseConcreteClass UseCase(Guid medicoId) => new(_cenario.Consultas, new UsuarioAtualFake(medicoId));
}
