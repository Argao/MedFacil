using MedFacil.Domain.Consultas;
using MedFacil.Domain.Consultas.Services;
using MedFacil.Domain.Medicos;
using MedFacil.Domain.Tests.Fakes;

namespace MedFacil.Domain.Tests.Consultas.Services;

public class HorariosLivresServiceTests
{
    private static readonly DateTime SextaAsOito = RelogioDeTeste.SextaAsOito;

    private readonly Medico _medico = MedicoDeTeste.ComExpedientePadrao();

    private readonly ConsultaRepositoryFake _consultas = new();

    [Fact]
    public async Task CA04_OfereceTresHorariosLivresDoMesmoMedico()
    {
        var horarios = await Buscar(new BuscaHorarios(_medico.Id, SextaAsOito));

        Assert.Equal([SextaAs(8, 30), SextaAs(9, 0), SextaAs(9, 30)], horarios);
    }

    [Fact]
    public async Task RN12_NaoOfereceHorarioOcupado()
    {
        _consultas.Com(new ConsultaBuilder().DoMedico(_medico.Id).ComInicio(SextaAs(9, 0)).Criar());

        var horarios = await Buscar(new BuscaHorarios(_medico.Id, SextaAsOito));

        Assert.Equal([SextaAs(8, 30), SextaAs(9, 30), SextaAs(10, 0)], horarios);
    }

    [Fact]
    public async Task RN12_HorarioDeOutroMedicoNaoOcupa()
    {
        _consultas.Com(new ConsultaBuilder().ComInicio(SextaAs(9, 0)).Criar());

        var horarios = await Buscar(new BuscaHorarios(_medico.Id, SextaAsOito));

        Assert.Contains(SextaAs(9, 0), horarios);
    }

    [Fact]
    public async Task RN12_NaoOfereceHorarioNoPassado()
    {
        var horarios = await Buscar(new BuscaHorarios(_medico.Id, SextaAs(9, 10)));

        Assert.Equal(SextaAs(9, 30), horarios[0]);
    }

    [Fact]
    public async Task NaoConflitaComAPropriaConsulta()
    {
        var propria = new ConsultaBuilder().DoMedico(_medico.Id).ComInicio(SextaAs(8, 30)).Criar();
        _consultas.Com(propria);

        var horarios = await Buscar(new BuscaHorarios(_medico.Id, SextaAsOito) { ConsultaIgnoradaId = propria.Id });

        Assert.Equal(SextaAs(8, 30), horarios[0]);
    }

    [Fact]
    public async Task SoProcuraNosProximosSeteDias()
    {
        var soSextaCedo = MedicoDeTeste.ComHorarios(
            HorarioAtendimento.Criar(DayOfWeek.Friday, FaixaHorario.Criar(new TimeOnly(8, 0), new TimeOnly(8, 30))));
        var servico = new HorariosLivresService(new MedicoRepositoryFake().Com(soSextaCedo), _consultas);

        var horarios = await servico.Proximos(new BuscaHorarios(soSextaCedo.Id, SextaAs(8, 10)));

        Assert.Equal([new DateTime(2026, 12, 11, 8, 0, 0)], horarios);
    }

    private Task<IReadOnlyList<DateTime>> Buscar(BuscaHorarios busca) =>
        new HorariosLivresService(new MedicoRepositoryFake().Com(_medico), _consultas).Proximos(busca);

    private static DateTime SextaAs(int hora, int minuto) => SextaAsOito.Date.AddHours(hora).AddMinutes(minuto);
}
