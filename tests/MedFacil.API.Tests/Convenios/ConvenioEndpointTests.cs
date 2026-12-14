using System.Net;
using System.Net.Http.Json;
using MedFacil.API.Tests.Infraestrutura;
using MedFacil.Application.Convenios;
using MedFacil.Application.Pacientes;
using MedFacil.Infrastructure.Persistence;

namespace MedFacil.API.Tests.Convenios;

public class ConvenioEndpointTests : ApiTestBase
{
    [Fact]
    public async Task CA18_ConvenioCadastradoPodeSerUsadoNaCarteirinha()
    {
        var resposta = await Cliente.PostAsJsonAsync("/api/convenios", new ConvenioInput("Bem Estar", 140m), Json);
        Assert.Equal(HttpStatusCode.Created, resposta.StatusCode);
        var convenio = await Ler<ConvenioOutput>(resposta);

        var atualizacao = await AtualizarCarlaComCarteirinha(convenio.Id);

        Assert.True(convenio.Ativo);
        Assert.Equal(HttpStatusCode.OK, atualizacao.StatusCode);
        Assert.Equal(convenio.Id, (await Ler<PacienteOutput>(atualizacao)).Carteirinha!.ConvenioId);
    }

    [Fact]
    public async Task CA19_ConvenioDesativadoRecusaCobrancaPorConvenio()
    {
        var consulta = await Agendar(new { PacienteId = DadosIniciais.DiegoAlvesId, MedicoId = DadosIniciais.AnaSouzaId, Inicio = SegundaAsNove, Tipo = "PrimeiraConsulta" });
        await ExecutarComSucesso(consulta.Id, "confirmacao");
        await RealizarComSucesso(consulta.Id);

        var desativado = await Ler<ConvenioOutput>(await Cliente.PostAsync($"/api/convenios/{DadosIniciais.SaudeMaisId}/desativacao", null));

        Assert.False(desativado.Ativo);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, (await Cliente.GetAsync($"/api/consultas/{consulta.Id}/cobranca?porConvenio=true")).StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, (await AtualizarCarlaComCarteirinha(DadosIniciais.SaudeMaisId)).StatusCode);
    }

    [Fact]
    public async Task ListaConveniosParaOsDoisPerfis()
    {
        var convenios = await Ler<List<ConvenioOutput>>(await ClienteMedico(DadosIniciais.AnaSouzaId).GetAsync("/api/convenios"));

        Assert.Equal([("Saúde Mais", true), ("Vida Plena", false)], convenios.Select(convenio => (convenio.Nome, convenio.Ativo)));
    }

    [Fact]
    public async Task DesativarConvenioInexistenteDevolve404() =>
        Assert.Equal(HttpStatusCode.NotFound, (await Cliente.PostAsync($"/api/convenios/{Guid.NewGuid()}/desativacao", null)).StatusCode);

    [Fact]
    public async Task ValorNegativoDevolve422() =>
        Assert.Equal(HttpStatusCode.UnprocessableEntity, (await Cliente.PostAsJsonAsync("/api/convenios", new ConvenioInput("Bem Estar", -1m), Json)).StatusCode);

    private Task<HttpResponseMessage> AtualizarCarlaComCarteirinha(Guid convenioId) =>
        Cliente.PutAsJsonAsync($"/api/pacientes/{DadosIniciais.CarlaMendesId}", new PacienteInput
        {
            Nome = "Carla Mendes",
            Cpf = "39053344705",
            Telefone = "11987654321",
            Carteirinha = new CarteirinhaInput(convenioId, "BE-1"),
        }, Json);
}
