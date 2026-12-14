using MedFacil.Domain.Common;

namespace MedFacil.Domain.Consultas;

public static class ConsultaRepositoryExtensions
{
    public static async Task<Consulta> ObterOuFalhar(this IConsultaRepository consultas, Guid id) =>
        await consultas.ObterPorId(id) ?? throw new EntidadeNaoEncontradaException("Consulta", id);
}
