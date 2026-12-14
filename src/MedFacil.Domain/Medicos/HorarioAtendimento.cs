using MedFacil.Domain.Consultas;

namespace MedFacil.Domain.Medicos;

public sealed record HorarioAtendimento
{
    public DayOfWeek DiaSemana { get; private set; }

    public FaixaHorario Faixa { get; private set; } = null!;

    private HorarioAtendimento()
    {
    }

    public static HorarioAtendimento Criar(DayOfWeek diaSemana, FaixaHorario faixa) =>
        new() { DiaSemana = diaSemana, Faixa = faixa };

    public bool Contem(PeriodoConsulta periodo) =>
        periodo.Inicio.DayOfWeek == DiaSemana
        && Faixa.Contem(TimeOnly.FromDateTime(periodo.Inicio), TimeOnly.FromDateTime(periodo.Fim));
}
