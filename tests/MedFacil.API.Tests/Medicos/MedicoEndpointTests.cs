using System.Net;
using System.Net.Http.Json;
using MedFacil.API.Tests.Infraestrutura;
using MedFacil.Application.Medicos;
using MedFacil.Infrastructure.Persistence;

namespace MedFacil.API.Tests.Medicos;

public class MedicoEndpointTests : ApiTestBase
{
    private static readonly HorarioAtendimentoInput SegundaDeManha = new()
    {
        DiaSemana = DayOfWeek.Monday,
        Inicio = new TimeOnly(8, 0),
        Fim = new TimeOnly(12, 0),
    };

    [Fact]
    public async Task CA16_MedicoCadastradoAceitaAgendamentoDeVinteMinutosNosHorarios()
    {
        var resposta = await Cadastrar(NovoMedico());
        Assert.Equal(HttpStatusCode.Created, resposta.StatusCode);
        var medico = await Ler<MedicoOutput>(resposta);

        var consulta = await Agendar(ConsultaCom(medico.Id, SegundaAsNove.AddMinutes(20)));
        var foraDoHorario = await PostAgendar(ConsultaCom(medico.Id, SegundaAsNove.AddHours(4)));
        var outroDia = await PostAgendar(ConsultaCom(medico.Id, SegundaAsNove.AddDays(1)));

        Assert.Equal(SegundaAsNove.AddMinutes(40), consulta.Fim);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foraDoHorario.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, outroDia.StatusCode);
    }

    [Fact]
    public async Task CA17_SemHorarioDevolve422() =>
        Assert.Equal(HttpStatusCode.UnprocessableEntity, (await Cadastrar(NovoMedico() with { Horarios = [] })).StatusCode);

    [Fact]
    public async Task HorarioQueTerminaAntesDeComecarDevolve422()
    {
        var invertido = new HorarioAtendimentoInput { DiaSemana = DayOfWeek.Monday, Inicio = new TimeOnly(12, 0), Fim = new TimeOnly(8, 0) };

        Assert.Equal(HttpStatusCode.UnprocessableEntity, (await Cadastrar(NovoMedico() with { Horarios = [invertido] })).StatusCode);
    }

    [Fact]
    public async Task AtualizarTrocaValorEApareceNaLista()
    {
        var resposta = await Cliente.PutAsJsonAsync($"/api/medicos/{DadosIniciais.BrunoLimaId}", NovoMedico() with { Nome = "Dr. Bruno Lima", ValorConsulta = 270m }, Json);
        var medicos = await Ler<List<MedicoOutput>>(await ClienteMedico(DadosIniciais.AnaSouzaId).GetAsync("/api/medicos"));

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        var bruno = Assert.Single(medicos, medico => medico.Id == DadosIniciais.BrunoLimaId);
        Assert.Equal((270m, "Dermatologia", 20), (bruno.ValorConsulta, bruno.Especialidade, bruno.DuracaoConsultaMinutos));
        Assert.Equal([SegundaDeManha.Inicio], bruno.Horarios.Select(horario => horario.Inicio));
    }

    [Fact]
    public async Task AtualizarMedicoInexistenteDevolve404() =>
        Assert.Equal(HttpStatusCode.NotFound, (await Cliente.PutAsJsonAsync($"/api/medicos/{Guid.NewGuid()}", NovoMedico(), Json)).StatusCode);

    [Fact]
    public async Task MedicoNaoCadastraMedico() =>
        Assert.Equal(HttpStatusCode.Forbidden, (await ClienteMedico(DadosIniciais.AnaSouzaId).PostAsJsonAsync("/api/medicos", NovoMedico(), Json)).StatusCode);

    private static MedicoInput NovoMedico() => new()
    {
        Nome = "Dra. Fernanda Reis",
        Especialidade = "Dermatologia",
        DuracaoConsultaMinutos = 20,
        ValorConsulta = 280m,
        Horarios = [SegundaDeManha],
    };

    private static object ConsultaCom(Guid medicoId, DateTime inicio) => new
    {
        PacienteId = DadosIniciais.CarlaMendesId,
        MedicoId = medicoId,
        Inicio = inicio,
        Tipo = "PrimeiraConsulta",
    };

    private Task<HttpResponseMessage> Cadastrar(MedicoInput medico) => Cliente.PostAsJsonAsync("/api/medicos", medico, Json);
}
