namespace MedFacil.Domain.Consultas.Services;

public interface IHorariosLivresService
{
    Task<IReadOnlyList<DateTime>> Proximos(BuscaHorarios busca);
}
