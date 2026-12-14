using MedFacil.Domain.Prontuarios;

namespace MedFacil.Application.Prontuarios;

public sealed record AdendoOutput
{
    public required string Texto { get; init; }

    public required Guid MedicoId { get; init; }

    public required DateTime Em { get; init; }

    public static AdendoOutput De(Adendo adendo) => new() { Texto = adendo.Texto, MedicoId = adendo.MedicoId, Em = adendo.Em };
}
