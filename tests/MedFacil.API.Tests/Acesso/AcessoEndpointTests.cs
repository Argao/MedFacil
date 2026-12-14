using System.Net;
using System.Net.Http.Json;
using MedFacil.API.Autorizacao;
using MedFacil.API.Tests.Infraestrutura;
using MedFacil.Application.Acesso;
using MedFacil.Domain.Usuarios;
using MedFacil.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;

namespace MedFacil.API.Tests.Acesso;

public class AcessoEndpointTests : ApiTestBase
{
    private static readonly string AgendaDaAna = $"/api/medicos/{DadosIniciais.AnaSouzaId}/agenda?data=2026-12-07";

    [Fact]
    public async Task CA01_LoginDevolveToken()
    {
        var resposta = await Login("ana.souza", "ana123");

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        var token = await Ler<TokenAcesso>(resposta);
        Assert.Equal(PerfilAcesso.Medico, token.Perfil);
        Assert.Equal(MedFacilApiFactory.SextaAsOito.AddHours(8), token.ExpiraEm);
        var cliente = ClienteAnonimo;
        cliente.DefaultRequestHeaders.Authorization = new("Bearer", token.Token);
        Assert.Equal(HttpStatusCode.OK, (await cliente.GetAsync(AgendaDaAna)).StatusCode);
    }

    [Fact]
    public async Task CA02_LoginComSenhaErradaDevolve401()
    {
        var senhaErrada = await Login("ana.souza", "errada");
        var loginInexistente = await Login("ninguem", "errada");

        Assert.Equal(HttpStatusCode.Unauthorized, senhaErrada.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, loginInexistente.StatusCode);
        Assert.Equal((await Ler<ProblemDetails>(senhaErrada)).Detail, (await Ler<ProblemDetails>(loginInexistente)).Detail);
    }

    [Fact]
    public async Task CA03_SemTokenDevolve401() =>
        Assert.Equal(HttpStatusCode.Unauthorized, (await ClienteAnonimo.GetAsync(AgendaDaAna)).StatusCode);

    [Fact]
    public async Task CA03_TokenVencidoDevolve401()
    {
        var cliente = ClienteAnonimo;
        cliente.DefaultRequestHeaders.Authorization = new("Bearer", TokenDe(Usuario.Secretaria(new Credencial("secretaria", "hash"))).Token);
        Assert.Equal(HttpStatusCode.OK, (await cliente.GetAsync(AgendaDaAna)).StatusCode);

        Factory.AjustarRelogioPara(MedFacilApiFactory.SextaAsOito.AddHours(9));

        Assert.Equal(HttpStatusCode.Unauthorized, (await cliente.GetAsync(AgendaDaAna)).StatusCode);
    }

    [Fact]
    public async Task CA04_MedicoAgendandoDevolve403()
    {
        var resposta = await ClienteMedico(DadosIniciais.AnaSouzaId)
            .PostAsJsonAsync("/api/consultas", PrimeiraConsulta(SegundaAsNove), Json);

        Assert.Equal(HttpStatusCode.Forbidden, resposta.StatusCode);
    }

    [Fact]
    public async Task CA05_SecretariaRealizandoDevolve403()
    {
        var consulta = await Agendar(PrimeiraConsulta(SegundaAsNove));
        await ExecutarComSucesso(consulta.Id, "confirmacao");

        var resposta = await Cliente.PostAsync($"/api/consultas/{consulta.Id}/realizacao", null);

        Assert.Equal(HttpStatusCode.Forbidden, resposta.StatusCode);
        Assert.Equal("Confirmada", SituacaoNoBanco(consulta.Id));
    }

    [Fact]
    public async Task CA06_MedicoRealizandoConsultaDeOutroDevolve403()
    {
        var consulta = await Agendar(PrimeiraConsulta(SegundaAsNove));
        await ExecutarComSucesso(consulta.Id, "confirmacao");

        var resposta = await ClienteMedico(DadosIniciais.BrunoLimaId).PostAsync($"/api/consultas/{consulta.Id}/realizacao", null);

        Assert.Equal(HttpStatusCode.Forbidden, resposta.StatusCode);
        Assert.Equal("Confirmada", SituacaoNoBanco(consulta.Id));
    }

    [Fact]
    public async Task CA07_AgendaAbreParaOsDoisPerfis()
    {
        Assert.Equal(HttpStatusCode.OK, (await Cliente.GetAsync(AgendaDaAna)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await ClienteMedico(DadosIniciais.BrunoLimaId).GetAsync(AgendaDaAna)).StatusCode);
    }

    [Fact]
    public async Task CA08_WebhookSemChaveDevolve401()
    {
        var mensagem = new { Telefone = "11987654321", Texto = "Confirmo" };
        var comChaveErrada = ClienteAnonimo;
        comChaveErrada.DefaultRequestHeaders.Add(ChaveIntegracaoFilter.Cabecalho, "chave-errada");

        Assert.Equal(HttpStatusCode.Unauthorized, (await ClienteAnonimo.PostAsJsonAsync("/api/assistente/mensagens", mensagem, Json)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await comChaveErrada.PostAsJsonAsync("/api/assistente/mensagens", mensagem, Json)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await Cliente.PostAsJsonAsync("/api/assistente/mensagens", mensagem, Json)).StatusCode);
    }

    [Fact]
    public async Task CA08_WebhookComChaveEhAceito() =>
        Assert.Equal(HttpStatusCode.OK, (await ClienteMensagens.PostAsJsonAsync("/api/assistente/mensagens", new { Telefone = "11987654321", Texto = "Confirmo" }, Json)).StatusCode);

    [Fact]
    public async Task MedicoNaoVeConversasDaAssistente() =>
        Assert.Equal(HttpStatusCode.Forbidden, (await ClienteMedico(DadosIniciais.AnaSouzaId).GetAsync("/api/conversas")).StatusCode);

    private Task<HttpResponseMessage> Login(string login, string senha) =>
        ClienteAnonimo.PostAsJsonAsync("/api/auth/login", new LoginInput(login, senha), Json);
}
