namespace MedFacil.Application.Agendamento;

public sealed class ConsultarAgendaDoDiaUseCase(IAgendaQuery agenda)
{
    public Task<IReadOnlyList<ItemAgendaOutput>> Executar(AgendaDoDiaInput input) => agenda.ListarDoDia(input);
}
