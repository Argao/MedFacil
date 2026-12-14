using MedFacil.Domain.Consultas;

namespace MedFacil.Infrastructure.Repositories;

public static class ConsultaQueryableExtensions
{
    public static IQueryable<Consulta> NoDia(this IQueryable<Consulta> consultas, DateOnly dia)
    {
        var inicioDoDia = dia.ToDateTime(TimeOnly.MinValue);
        var inicioDoDiaSeguinte = inicioDoDia.AddDays(1);
        return consultas.Where(consulta => consulta.Periodo.Inicio >= inicioDoDia && consulta.Periodo.Inicio < inicioDoDiaSeguinte);
    }
}
