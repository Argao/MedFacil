using MedFacil.Domain.Common;
using MedFacil.Domain.Medicos;

namespace MedFacil.Application.Medicos;

public sealed record MedicoInput
{
    public required string Nome { get; init; }

    public required string Especialidade { get; init; }

    public required int DuracaoConsultaMinutos { get; init; }

    public required decimal ValorConsulta { get; init; }

    public required IReadOnlyList<HorarioAtendimentoInput> Horarios { get; init; }

    public DadosMedico ParaDados() => new()
    {
        Nome = Nome,
        Especialidade = Especialidade,
        DuracaoConsulta = TimeSpan.FromMinutes(DuracaoConsultaMinutos),
        ValorConsulta = Dinheiro.Criar(ValorConsulta),
        Horarios = Horarios.Select(horario => horario.ParaHorario()).ToList(),
    };
}
