using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using MedFacil.API.Autorizacao;
using MedFacil.Application.Acesso;
using MedFacil.Application.Agendamento;
using MedFacil.Domain.Usuarios;
using MedFacil.Infrastructure.Persistence;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MedFacil.API.Tests.Infraestrutura;

public abstract class ApiTestBase : IDisposable
{
    protected static readonly DateTime SegundaAsNove = new(2026, 12, 7, 9, 0, 0);

    protected static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() },
    };

    protected ApiTestBase() => Cliente = ClienteCom(Usuario.Secretaria(new Credencial("secretaria", "hash")));

    protected MedFacilApiFactory Factory { get; } = new();

    protected HttpClient Cliente { get; }

    protected HttpClient ClienteAnonimo => Factory.CreateClient();

    protected HttpClient ClienteMensagens
    {
        get
        {
            var cliente = Factory.CreateClient();
            cliente.DefaultRequestHeaders.Add(ChaveIntegracaoFilter.Cabecalho, ChaveDeIntegracao);
            return cliente;
        }
    }

    protected string ChaveDeIntegracao =>
        Factory.Services.GetRequiredService<IConfiguration>()["Integracao:ChaveMensagens"]!;

    protected HttpClient ClienteMedico(Guid medicoId) =>
        ClienteCom(Usuario.DoMedico(new Credencial("medico", "hash"), medicoId));

    protected HttpClient ClienteCom(Usuario usuario) =>
        Factory.CreateDefaultClient(new TokenNovoHandler(() => TokenDe(usuario).Token));

    protected TokenAcesso TokenDe(Usuario usuario) => Factory.Services.GetRequiredService<IGeradorToken>().Gerar(usuario);

    public void Dispose()
    {
        Cliente.Dispose();
        Factory.Dispose();
        GC.SuppressFinalize(this);
    }

    protected static object PrimeiraConsulta(DateTime inicio) => new
    {
        PacienteId = DadosIniciais.CarlaMendesId,
        MedicoId = DadosIniciais.AnaSouzaId,
        Inicio = inicio,
        Tipo = "PrimeiraConsulta",
    };

    protected static async Task<T> Ler<T>(HttpResponseMessage resposta) =>
        (await resposta.Content.ReadFromJsonAsync<T>(Json))!;

    protected Task<HttpResponseMessage> PostAgendar(object corpo) => Cliente.PostAsJsonAsync("/api/consultas", corpo, Json);

    protected async Task<ConsultaOutput> Agendar(object corpo)
    {
        var resposta = await PostAgendar(corpo);
        Assert.Equal(HttpStatusCode.Created, resposta.StatusCode);
        return await Ler<ConsultaOutput>(resposta);
    }

    protected Task<HttpResponseMessage> Executar(Guid consultaId, string acao) =>
        Cliente.PostAsync($"/api/consultas/{consultaId}/{acao}", null);

    protected async Task<ConsultaOutput> ExecutarComSucesso(Guid consultaId, string acao)
    {
        var resposta = await Executar(consultaId, acao);
        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        return await Ler<ConsultaOutput>(resposta);
    }

    protected Task<HttpResponseMessage> ExecutarRealizacao(Guid consultaId) =>
        ClienteMedico(DadosIniciais.AnaSouzaId).PostAsync($"/api/consultas/{consultaId}/realizacao", null);

    protected async Task<ConsultaOutput> RealizarComSucesso(Guid consultaId)
    {
        var resposta = await ExecutarRealizacao(consultaId);
        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        return await Ler<ConsultaOutput>(resposta);
    }

    protected string SituacaoNoBanco(Guid consultaId)
    {
        using var scope = Factory.Services.CreateScope();
        var contexto = scope.ServiceProvider.GetRequiredService<MedFacilDbContext>();
        return contexto.Consultas.Single(consulta => consulta.Id == consultaId).Situacao.Nome;
    }
}
