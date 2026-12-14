using MedFacil.Application.Agendamento;
using MedFacil.Domain.Common;
using MedFacil.Domain.Consultas;
using MedFacil.Domain.Tests.Fakes;

namespace MedFacil.Application.Tests.Agendamento;

public class AgendarConsultaUseCaseTests
{
    private readonly CenarioAgendamento _cenario = new();

    private readonly AgendarConsultaUseCase _useCase;

    public AgendarConsultaUseCaseTests() => _useCase = new AgendarConsultaUseCase(_cenario.Agendamento, _cenario.Consultas);

    [Fact]
    public async Task CA01_AgendaESalvaConsultaAgendada()
    {
        var consulta = await _useCase.Executar(Input(_cenario.PacienteId));

        var salva = Assert.Single(_cenario.Consultas.Consultas);
        Assert.Equal(salva.Id, consulta.Id);
        Assert.Equal("Agendada", consulta.Situacao);
        Assert.Equal(TipoConsulta.PrimeiraConsulta, consulta.Tipo);
        Assert.Equal(ConsultaBuilder.SegundaAsNove, consulta.Inicio);
        Assert.Equal(ConsultaBuilder.SegundaAsNove.AddMinutes(30), consulta.Fim);
    }

    [Fact]
    public async Task CA04_PacienteNaoCadastradoNaoSalvaNada()
    {
        await Assert.ThrowsAsync<EntidadeNaoEncontradaException>(() => _useCase.Executar(Input(Guid.NewGuid())));
        Assert.Empty(_cenario.Consultas.Consultas);
    }

    [Fact]
    public async Task CA05_HorarioNoPassadoNaoSalvaNada()
    {
        _cenario.Relogio.Advance(TimeSpan.FromDays(10));

        await Assert.ThrowsAsync<AgendamentoNoPassadoException>(() => _useCase.Executar(Input(_cenario.PacienteId)));
        Assert.Empty(_cenario.Consultas.Consultas);
    }

    private AgendarConsultaInput Input(Guid pacienteId) => new()
    {
        PacienteId = pacienteId,
        MedicoId = _cenario.Medico.Id,
        Inicio = ConsultaBuilder.SegundaAsNove,
        Tipo = TipoConsulta.PrimeiraConsulta,
    };
}
