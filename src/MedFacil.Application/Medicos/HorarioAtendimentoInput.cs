using MedFacil.Domain.Medicos;

namespace MedFacil.Application.Medicos;

public sealed record HorarioAtendimentoInput
{
    public required DayOfWeek DiaSemana { get; init; }

    public required TimeOnly Inicio { get; init; }

    public required TimeOnly Fim { get; init; }

    public HorarioAtendimento ParaHorario() => HorarioAtendimento.Criar(DiaSemana, FaixaHorario.Criar(Inicio, Fim));
}
