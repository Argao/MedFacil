namespace MedFacil.Domain.Assistente;

public sealed record DadosAberturaConversa
{
    public required string Telefone { get; init; }

    public required DateTime AbertaEm { get; init; }

    public Guid? PacienteId { get; init; }

    public Guid? ConsultaId { get; init; }

    public ResumoConsulta? Resumo { get; init; }

    public bool PacienteComHistoricoDeFaltas { get; init; }
}
