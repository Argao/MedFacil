using MedFacil.Domain.Consultas;

namespace MedFacil.Application.Agendamento;

public sealed record ConsultaOutput
{
    public required Guid Id { get; init; }

    public required Guid PacienteId { get; init; }

    public required Guid MedicoId { get; init; }

    public required DateTime Inicio { get; init; }

    public required DateTime Fim { get; init; }

    public required TipoConsulta Tipo { get; init; }

    public required string Situacao { get; init; }

    public Guid? ConsultaOrigemId { get; init; }

    public static ConsultaOutput De(Consulta consulta) => new()
    {
        Id = consulta.Id,
        PacienteId = consulta.PacienteId,
        MedicoId = consulta.MedicoId,
        Inicio = consulta.Periodo.Inicio,
        Fim = consulta.Periodo.Fim,
        Tipo = consulta.Tipo,
        Situacao = consulta.Situacao.Nome,
        ConsultaOrigemId = consulta.ConsultaOrigemId,
    };
}
