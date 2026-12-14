using MedFacil.Domain.Common;

namespace MedFacil.Domain.Medicos;

public sealed record DadosMedico
{
    public required string Nome { get; init; }

    public required string Especialidade { get; init; }

    public required TimeSpan DuracaoConsulta { get; init; }

    public required Dinheiro ValorConsulta { get; init; }

    public required IReadOnlyCollection<HorarioAtendimento> Horarios { get; init; }
}
