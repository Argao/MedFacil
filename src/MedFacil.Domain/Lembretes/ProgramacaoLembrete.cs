namespace MedFacil.Domain.Lembretes;

public sealed record ProgramacaoLembrete
{
    public required Guid ConsultaId { get; init; }

    public required DateTime InicioConsulta { get; init; }

    public required DateTime Agora { get; init; }
}
