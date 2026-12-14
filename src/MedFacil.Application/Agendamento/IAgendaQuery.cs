namespace MedFacil.Application.Agendamento;

public interface IAgendaQuery
{
    Task<IReadOnlyList<ItemAgendaOutput>> ListarDoDia(AgendaDoDiaInput input);
}
