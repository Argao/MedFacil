using System.Net;
using System.Net.Http.Json;
using MedFacil.API.Tests.Infraestrutura;
using MedFacil.Application.Prontuarios;
using MedFacil.Domain.Usuarios;
using MedFacil.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;

namespace MedFacil.API.Tests.Prontuarios;

public class ProntuarioEndpointTests : ApiTestBase
{
    private static readonly string ProntuarioDaCarla = $"/api/pacientes/{DadosIniciais.CarlaMendesId}/prontuario";

    private static readonly DadosClinicosInput Dados = new()
    {
        Queixa = "Dor de cabeça há 3 dias",
        Exame = "PA 12x8",
        HipoteseDiagnostica = "Cefaleia tensional",
        Conduta = "Analgésico",
    };

    [Fact]
    public async Task CA01_MedicoRegistraAtendimentoDeConsultaRealizada()
    {
        var consultaId = await ConsultaRealizadaDaAna(SegundaAsNove);

        var resposta = await Registrar(consultaId);

        Assert.Equal(HttpStatusCode.Created, resposta.StatusCode);
        var atendimento = await Ler<AtendimentoOutput>(resposta);
        Assert.Equal(("EmEdicao", DadosIniciais.AnaSouzaId, "Analgésico"), (atendimento.Situacao, atendimento.MedicoId, atendimento.Conduta));
    }

    [Fact]
    public async Task CA02_ConsultaConfirmadaDevolve422()
    {
        var consulta = await Agendar(PrimeiraConsulta(SegundaAsNove));
        await ExecutarComSucesso(consulta.Id, "confirmacao");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, (await Registrar(consulta.Id)).StatusCode);
    }

    [Fact]
    public async Task CA03_ConsultaDeOutroMedicoDevolve403()
    {
        var consultaId = await ConsultaRealizadaDaAna(SegundaAsNove);

        var resposta = await (await Medico("bruno.lima")).PostAsJsonAsync(Atendimento(consultaId), Dados, Json);

        Assert.Equal(HttpStatusCode.Forbidden, resposta.StatusCode);
    }

    [Fact]
    public async Task CA04_SegundoAtendimentoDevolve409()
    {
        var consultaId = await ConsultaRealizadaDaAna(SegundaAsNove);
        await Registrar(consultaId);

        Assert.Equal(HttpStatusCode.Conflict, (await Registrar(consultaId)).StatusCode);
    }

    [Fact]
    public async Task CA05_EdicaoEmEdicaoDevolve200()
    {
        var consultaId = await AtendimentoRegistrado();

        var resposta = await (await Ana()).PutAsJsonAsync(Atendimento(consultaId), Dados with { Conduta = "Neurologista" }, Json);

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        Assert.Equal("Neurologista", Assert.Single((await Ler<ProntuarioOutput>(resposta)).Atendimentos).Conduta);
    }

    [Fact]
    public async Task CA06_ExclusaoEmEdicaoDevolve204()
    {
        var consultaId = await AtendimentoRegistrado();

        var resposta = await (await Ana()).DeleteAsync(Atendimento(consultaId));

        Assert.Equal(HttpStatusCode.NoContent, resposta.StatusCode);
        Assert.Empty((await ObterProntuario()).Atendimentos);
    }

    [Fact]
    public async Task CA07_EdicaoDeFinalizadoDevolve422()
    {
        var consultaId = await AtendimentoFinalizado();
        var ana = await Ana();

        Assert.Equal(HttpStatusCode.UnprocessableEntity, (await ana.PutAsJsonAsync(Atendimento(consultaId), Dados with { Conduta = "Outra" }, Json)).StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, (await ana.DeleteAsync(Atendimento(consultaId))).StatusCode);
        Assert.Equal("Analgésico", Assert.Single((await ObterProntuario()).Atendimentos).Conduta);
    }

    [Fact]
    public async Task CA08_AdendoEmFinalizadoDevolve201()
    {
        var consultaId = await AtendimentoFinalizado();

        var resposta = await AdicionarAdendo(consultaId, "Paciente relatou melhora.");

        Assert.Equal(HttpStatusCode.Created, resposta.StatusCode);
        var adendo = Assert.Single(Assert.Single((await Ler<ProntuarioOutput>(resposta)).Atendimentos).Adendos);
        Assert.Equal(("Paciente relatou melhora.", DadosIniciais.AnaSouzaId, MedFacilApiFactory.SextaAsOito), (adendo.Texto, adendo.MedicoId, adendo.Em));
    }

    [Fact]
    public async Task CA09_AdendoEmEdicaoDevolve422()
    {
        var consultaId = await AtendimentoRegistrado();

        Assert.Equal(HttpStatusCode.UnprocessableEntity, (await AdicionarAdendo(consultaId, "Texto")).StatusCode);
    }

    [Fact]
    public async Task CA10_ProntuarioTrazAntecedentesAtendimentosEAdendosEmOrdem()
    {
        var segunda = await AtendimentoFinalizado();
        await AdicionarAdendo(segunda, "Adendo");
        await AtualizarAntecedentes();
        var terca = await ConsultaRealizadaDaAna(SegundaAsNove.AddDays(1));
        Factory.AjustarRelogioPara(MedFacilApiFactory.SextaAsOito.AddHours(1));
        await Registrar(terca);

        var prontuario = await ObterProntuario();

        Assert.Equal("Dipirona", prontuario.Antecedentes.Alergias);
        Assert.Equal([segunda, terca], prontuario.Atendimentos.Select(atendimento => atendimento.ConsultaId));
        Assert.Single(prontuario.Atendimentos[0].Adendos);
    }

    [Fact]
    public async Task ProntuarioDePacienteSemRegistrosVemVazio()
    {
        var prontuario = await ObterProntuario();

        Assert.Equal(DadosIniciais.CarlaMendesId, prontuario.PacienteId);
        Assert.Empty(prontuario.Atendimentos);
        Assert.Null(prontuario.UltimoRegistroEm);
    }

    [Fact]
    public async Task CA11_AtualizarAntecedentes()
    {
        var resposta = await AtualizarAntecedentes();

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        var antecedentes = (await Ler<ProntuarioOutput>(resposta)).Antecedentes;
        Assert.Equal(("Dipirona", "Hipertensão", "Losartana 50 mg"), (antecedentes.Alergias, antecedentes.Doencas, antecedentes.Medicamentos));
    }

    [Fact]
    public async Task CA12_SecretariaRecebe403EmTodasAsRotasDoProntuario()
    {
        var consultaId = await AtendimentoRegistrado();

        var respostas = new[]
        {
            await Cliente.GetAsync(ProntuarioDaCarla),
            await Cliente.DeleteAsync(ProntuarioDaCarla),
            await Cliente.PutAsJsonAsync($"{ProntuarioDaCarla}/antecedentes", Antecedentes(), Json),
            await Cliente.GetAsync($"{ProntuarioDaCarla}/acessos"),
            await Cliente.PostAsJsonAsync(Atendimento(consultaId), Dados, Json),
            await Cliente.PutAsJsonAsync(Atendimento(consultaId), Dados, Json),
            await Cliente.DeleteAsync(Atendimento(consultaId)),
            await Cliente.PostAsync($"{Atendimento(consultaId)}/finalizacao", null),
            await Cliente.PostAsJsonAsync($"{Atendimento(consultaId)}/adendos", new { Texto = "x" }, Json),
        };

        Assert.All(respostas, resposta => Assert.Equal(HttpStatusCode.Forbidden, resposta.StatusCode));
    }

    [Fact]
    public async Task CA13_CA14_AcessosListamUsuarioTipoEData()
    {
        await AtualizarAntecedentes();
        Factory.AjustarRelogioPara(MedFacilApiFactory.SextaAsOito.AddMinutes(10));
        await (await Medico("bruno.lima")).GetAsync(ProntuarioDaCarla);

        var acessos = await Ler<List<AcessoProntuarioOutput>>(await (await Ana()).GetAsync($"{ProntuarioDaCarla}/acessos"));

        Assert.Equal(
            [("ana.souza", "Alteracao", MedFacilApiFactory.SextaAsOito), ("bruno.lima", "Leitura", MedFacilApiFactory.SextaAsOito.AddMinutes(10))],
            acessos.Select(acesso => (acesso.Login, acesso.Tipo, acesso.Em)));
    }

    [Fact]
    public async Task CA15_ExclusaoAntesDeVinteAnosDevolve422()
    {
        await AtualizarAntecedentes();
        Factory.AjustarRelogioPara(MedFacilApiFactory.SextaAsOito.AddYears(5));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, (await (await Ana()).DeleteAsync(ProntuarioDaCarla)).StatusCode);
    }

    [Fact]
    public async Task CA16_ExclusaoDepoisDeVinteAnosDevolve204()
    {
        await AtualizarAntecedentes();
        Factory.AjustarRelogioPara(MedFacilApiFactory.SextaAsOito.AddYears(21));
        var ana = await Ana();

        Assert.Equal(HttpStatusCode.NoContent, (await ana.DeleteAsync(ProntuarioDaCarla)).StatusCode);
        Assert.Null((await ObterProntuario()).UltimoRegistroEm);
        Assert.Equal(2, (await Ler<List<AcessoProntuarioOutput>>(await ana.GetAsync($"{ProntuarioDaCarla}/acessos"))).Count(acesso => acesso.Tipo == "Alteracao"));
    }

    [Fact]
    public async Task ExcluirProntuarioInexistenteDevolve404() =>
        Assert.Equal(HttpStatusCode.NotFound, (await (await Ana()).DeleteAsync(ProntuarioDaCarla)).StatusCode);

    [Fact]
    public async Task AlterarAtendimentoInexistenteDevolve404() =>
        Assert.Equal(HttpStatusCode.NotFound, (await (await Ana()).PostAsync($"{Atendimento(Guid.NewGuid())}/finalizacao", null)).StatusCode);

    [Fact]
    public async Task AtendimentoSemCampoObrigatorioDevolve400()
    {
        var consultaId = await ConsultaRealizadaDaAna(SegundaAsNove);

        var resposta = await (await Ana()).PostAsJsonAsync(Atendimento(consultaId), new { Queixa = "Dor" }, Json);

        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
    }

    private static string Atendimento(Guid consultaId) => $"/api/consultas/{consultaId}/atendimento";

    private static AntecedentesInput Antecedentes() =>
        new() { Alergias = "Dipirona", Doencas = "Hipertensão", Medicamentos = "Losartana 50 mg" };

    private Task<HttpClient> Ana() => Medico("ana.souza");

    private async Task<HttpClient> Medico(string login)
    {
        using var scope = Factory.Services.CreateScope();
        var usuario = await scope.ServiceProvider.GetRequiredService<IUsuarioRepository>().ObterPorLogin(login);
        return ClienteCom(usuario!);
    }

    private async Task<Guid> ConsultaRealizadaDaAna(DateTime inicio)
    {
        var consulta = await Agendar(PrimeiraConsulta(inicio));
        await ExecutarComSucesso(consulta.Id, "confirmacao");
        await RealizarComSucesso(consulta.Id);
        return consulta.Id;
    }

    private async Task<HttpResponseMessage> Registrar(Guid consultaId) =>
        await (await Ana()).PostAsJsonAsync(Atendimento(consultaId), Dados, Json);

    private async Task<Guid> AtendimentoRegistrado()
    {
        var consultaId = await ConsultaRealizadaDaAna(SegundaAsNove);
        Assert.Equal(HttpStatusCode.Created, (await Registrar(consultaId)).StatusCode);
        return consultaId;
    }

    private async Task<Guid> AtendimentoFinalizado()
    {
        var consultaId = await AtendimentoRegistrado();
        Assert.Equal(HttpStatusCode.OK, (await (await Ana()).PostAsync($"{Atendimento(consultaId)}/finalizacao", null)).StatusCode);
        return consultaId;
    }

    private async Task<HttpResponseMessage> AdicionarAdendo(Guid consultaId, string texto) =>
        await (await Ana()).PostAsJsonAsync($"{Atendimento(consultaId)}/adendos", new { Texto = texto }, Json);

    private async Task<HttpResponseMessage> AtualizarAntecedentes() =>
        await (await Ana()).PutAsJsonAsync($"{ProntuarioDaCarla}/antecedentes", Antecedentes(), Json);

    private async Task<ProntuarioOutput> ObterProntuario() =>
        await Ler<ProntuarioOutput>(await (await Ana()).GetAsync(ProntuarioDaCarla));
}
