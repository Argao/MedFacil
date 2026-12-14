using MedFacil.Domain.Medicos;

namespace MedFacil.Application.Medicos;

public sealed record MedicoOutput
{
    public required Guid Id { get; init; }

    public required string Nome { get; init; }

    public required string Especialidade { get; init; }

    public required int DuracaoConsultaMinutos { get; init; }

    public required decimal ValorConsulta { get; init; }

    public required IReadOnlyList<HorarioAtendimentoOutput> Horarios { get; init; }

    public static MedicoOutput De(Medico medico) => new()
    {
        Id = medico.Id,
        Nome = medico.Nome,
        Especialidade = medico.Especialidade,
        DuracaoConsultaMinutos = (int)medico.DuracaoConsulta.TotalMinutes,
        ValorConsulta = medico.ValorConsulta.Valor,
        Horarios = medico.HorariosAtendimento
            .OrderBy(horario => horario.DiaSemana)
            .ThenBy(horario => horario.Faixa.Inicio)
            .Select(HorarioAtendimentoOutput.De)
            .ToList(),
    };
}
