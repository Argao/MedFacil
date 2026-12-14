using System.Net;
using MedFacil.API.Tests.Infraestrutura;
using MedFacil.Application.Agendamento;
using MedFacil.Domain.Consultas;
using MedFacil.Infrastructure.Persistence;

namespace MedFacil.API.Tests.Agenda;

public class AgendaEndpointTests : ApiTestBase
{
    [Fact]
    public async Task CA14_AgendaDoDiaVemOrdenadaComPacienteTipoESituacao()
    {
        var dasDez = await Agendar(PrimeiraConsulta(SegundaAsNove.AddHours(1)));
        var dasNove = await Agendar(PrimeiraConsultaDoDiego(SegundaAsNove));
        var dasQuinze = await Agendar(PrimeiraConsulta(SegundaAsNove.AddHours(6)));
        await ExecutarComSucesso(dasNove.Id, "confirmacao");

        var agenda = await ObterAgenda(DadosIniciais.AnaSouzaId, "2026-12-07");

        Assert.Equal([dasNove.Id, dasDez.Id, dasQuinze.Id], agenda.Select(item => item.ConsultaId));
        var primeira = agenda[0];
        Assert.Equal("Diego Alves", primeira.PacienteNome);
        Assert.Equal(TipoConsulta.PrimeiraConsulta, primeira.Tipo);
        Assert.Equal("Confirmada", primeira.Situacao);
        Assert.Equal(SegundaAsNove, primeira.Inicio);
        Assert.Equal("Carla Mendes", agenda[1].PacienteNome);
        Assert.Equal("Agendada", agenda[1].Situacao);
    }

    [Fact]
    public async Task AgendaNaoTrazConsultasDeOutroDiaOuOutroMedico()
    {
        await Agendar(PrimeiraConsulta(SegundaAsNove.AddDays(1)));
        await Agendar(new
        {
            PacienteId = DadosIniciais.CarlaMendesId,
            MedicoId = DadosIniciais.BrunoLimaId,
            Inicio = SegundaAsNove,
            Tipo = "PrimeiraConsulta",
        });

        var agenda = await ObterAgenda(DadosIniciais.AnaSouzaId, "2026-12-07");

        Assert.Empty(agenda);
    }

    [Fact]
    public async Task AgendaSemDataDevolve400()
    {
        var resposta = await Cliente.GetAsync($"/api/medicos/{DadosIniciais.AnaSouzaId}/agenda");

        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
    }

    private static object PrimeiraConsultaDoDiego(DateTime inicio) => new
    {
        PacienteId = DadosIniciais.DiegoAlvesId,
        MedicoId = DadosIniciais.AnaSouzaId,
        Inicio = inicio,
        Tipo = "PrimeiraConsulta",
    };

    private async Task<List<ItemAgendaOutput>> ObterAgenda(Guid medicoId, string data)
    {
        var resposta = await Cliente.GetAsync($"/api/medicos/{medicoId}/agenda?data={data}");
        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        return await Ler<List<ItemAgendaOutput>>(resposta);
    }
}
