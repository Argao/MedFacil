using MedFacil.Domain.Prontuarios;

namespace MedFacil.Application.Prontuarios;

public sealed record ProntuarioOutput
{
    public required Guid PacienteId { get; init; }

    public required AntecedentesOutput Antecedentes { get; init; }

    public DateTime? UltimoRegistroEm { get; init; }

    public required IReadOnlyList<AtendimentoOutput> Atendimentos { get; init; }

    public static ProntuarioOutput De(Prontuario prontuario) => new()
    {
        PacienteId = prontuario.PacienteId,
        Antecedentes = AntecedentesOutput.De(prontuario.Antecedentes),
        UltimoRegistroEm = prontuario.UltimoRegistroEm,
        Atendimentos = prontuario.Atendimentos.OrderBy(atendimento => atendimento.RegistradoEm).Select(AtendimentoOutput.De).ToList(),
    };

    public static ProntuarioOutput Vazio(Guid pacienteId) => new()
    {
        PacienteId = pacienteId,
        Antecedentes = AntecedentesOutput.De(Domain.Prontuarios.Antecedentes.Nenhum),
        Atendimentos = [],
    };
}
