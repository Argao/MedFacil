using MedFacil.Domain.Medicos;

namespace MedFacil.Application.Medicos;

public sealed record HorarioAtendimentoOutput
{
    public required DayOfWeek DiaSemana { get; init; }

    public required TimeOnly Inicio { get; init; }

    public required TimeOnly Fim { get; init; }

    public static HorarioAtendimentoOutput De(HorarioAtendimento horario) => new()
    {
        DiaSemana = horario.DiaSemana,
        Inicio = horario.Faixa.Inicio,
        Fim = horario.Faixa.Fim,
    };
}
