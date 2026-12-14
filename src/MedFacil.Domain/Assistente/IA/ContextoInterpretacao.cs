namespace MedFacil.Domain.Assistente.IA;

public sealed record ContextoInterpretacao
{
    public required string PacienteNome { get; init; }

    public required string MedicoNome { get; init; }

    public required DateTime DataHoraConsulta { get; init; }

    public required string Mensagem { get; init; }

    public required IReadOnlyList<DateTime> HorariosOferecidos { get; init; }
}
