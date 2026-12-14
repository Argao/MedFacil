using MedFacil.Domain.Assistente;

namespace MedFacil.Application.Assistente;

public sealed record ConsultaAlvo
{
    public required Guid PacienteId { get; init; }

    public Guid? ConsultaId { get; init; }

    public ResumoConsulta? Resumo { get; init; }
}
