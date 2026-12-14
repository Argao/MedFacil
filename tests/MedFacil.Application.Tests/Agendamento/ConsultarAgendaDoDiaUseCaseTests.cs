using MedFacil.Application.Agendamento;
using MedFacil.Domain.Consultas;

namespace MedFacil.Application.Tests.Agendamento;

public class ConsultarAgendaDoDiaUseCaseTests
{
    [Fact]
    public async Task CA14_ConsultarAgendaDevolveOQueAQueryRetorna()
    {
        var item = new ItemAgendaOutput
        {
            ConsultaId = Guid.NewGuid(),
            Inicio = new DateTime(2026, 12, 7, 9, 0, 0),
            Fim = new DateTime(2026, 12, 7, 9, 30, 0),
            PacienteId = Guid.NewGuid(),
            PacienteNome = "Carla Mendes",
            Tipo = TipoConsulta.PrimeiraConsulta,
            Situacao = "Agendada",
        };
        var input = new AgendaDoDiaInput(Guid.NewGuid(), new DateOnly(2026, 12, 7));
        var query = new AgendaQueryFake(input, [item]);

        var agenda = await new ConsultarAgendaDoDiaUseCase(query).Executar(input);

        Assert.Equal([item], agenda);
    }

    private sealed class AgendaQueryFake(AgendaDoDiaInput esperado, IReadOnlyList<ItemAgendaOutput> itens) : IAgendaQuery
    {
        public Task<IReadOnlyList<ItemAgendaOutput>> ListarDoDia(AgendaDoDiaInput input) =>
            Task.FromResult(input == esperado ? itens : []);
    }
}
