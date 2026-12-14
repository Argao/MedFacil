using MedFacil.Domain.Prontuarios;

namespace MedFacil.Application.Prontuarios;

public sealed record AtendimentoOutput
{
    public required Guid ConsultaId { get; init; }

    public required Guid MedicoId { get; init; }

    public required string Situacao { get; init; }

    public required DateTime RegistradoEm { get; init; }

    public DateTime? FinalizadoEm { get; init; }

    public required string Queixa { get; init; }

    public required string Exame { get; init; }

    public required string HipoteseDiagnostica { get; init; }

    public required string Conduta { get; init; }

    public required IReadOnlyList<AdendoOutput> Adendos { get; init; }

    public static AtendimentoOutput De(Atendimento atendimento) => new()
    {
        ConsultaId = atendimento.ConsultaId,
        MedicoId = atendimento.MedicoId,
        Situacao = atendimento.Situacao.Nome,
        RegistradoEm = atendimento.RegistradoEm,
        FinalizadoEm = atendimento.FinalizadoEm,
        Queixa = atendimento.Dados.Queixa,
        Exame = atendimento.Dados.Exame,
        HipoteseDiagnostica = atendimento.Dados.HipoteseDiagnostica,
        Conduta = atendimento.Dados.Conduta,
        Adendos = atendimento.Adendos.OrderBy(adendo => adendo.Em).Select(AdendoOutput.De).ToList(),
    };
}
