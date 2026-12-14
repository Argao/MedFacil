using MedFacil.Domain.Convenios;

namespace MedFacil.Application.Convenios;

public sealed record ConvenioOutput
{
    public required Guid Id { get; init; }

    public required string Nome { get; init; }

    public required decimal ValorConsulta { get; init; }

    public required bool Ativo { get; init; }

    public static ConvenioOutput De(Convenio convenio) => new()
    {
        Id = convenio.Id,
        Nome = convenio.Nome,
        ValorConsulta = convenio.ValorConsulta.Valor,
        Ativo = convenio.Ativo,
    };
}
