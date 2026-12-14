using MedFacil.Domain.Common;
using MedFacil.Domain.Medicos;

namespace MedFacil.Domain.Consultas.Services;

public sealed class HorariosLivresService(IMedicoRepository medicos, IConsultaRepository consultas)
    : IHorariosLivresService
{
    private const int JanelaDias = 7;

    private const int QuantidadeOfertada = 3;

    public async Task<IReadOnlyList<DateTime>> Proximos(BuscaHorarios busca)
    {
        var medico = await medicos.ObterPorId(busca.MedicoId)
            ?? throw new EntidadeNaoEncontradaException("Médico", busca.MedicoId);
        var livres = new List<DateTime>();
        foreach (var dia in DiasDaJanela(busca.APartirDe))
            livres.AddRange(await LivresNoDia(medico, new BuscaNoDia(busca, dia)));
        return livres.Take(QuantidadeOfertada).ToList();
    }

    private static IEnumerable<DateOnly> DiasDaJanela(DateTime aPartirDe) =>
        Enumerable.Range(0, JanelaDias + 1).Select(dias => DateOnly.FromDateTime(aPartirDe).AddDays(dias));

    private async Task<IEnumerable<DateTime>> LivresNoDia(Medico medico, BuscaNoDia busca)
    {
        var ocupadas = (await consultas.ListarDoMedicoNoDia(medico.Id, busca.Dia))
            .Where(consulta => consulta.Id != busca.Original.ConsultaIgnoradaId)
            .ToList();
        return medico.IniciosPossiveisNo(busca.Dia)
            .Where(inicio => DentroDaJanela(inicio, busca.Original.APartirDe))
            .Select(medico.PeriodoComecandoEm)
            .Where(periodo => !ocupadas.Exists(consulta => consulta.ConflitaCom(periodo)))
            .Select(periodo => periodo.Inicio);
    }

    private static bool DentroDaJanela(DateTime inicio, DateTime aPartirDe) =>
        inicio > aPartirDe && inicio <= aPartirDe.AddDays(JanelaDias);

    private sealed record BuscaNoDia(BuscaHorarios Original, DateOnly Dia);
}
