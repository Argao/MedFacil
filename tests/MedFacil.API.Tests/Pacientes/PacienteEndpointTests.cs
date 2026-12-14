using System.Net;
using System.Net.Http.Json;
using MedFacil.API.Tests.Infraestrutura;
using MedFacil.Application.Convenios;
using MedFacil.Application.Pacientes;
using MedFacil.Application.Cobrancas;
using MedFacil.Infrastructure.Persistence;

namespace MedFacil.API.Tests.Pacientes;

public class PacienteEndpointTests : ApiTestBase
{
    private static readonly DateTime DomingoAsNove = SegundaAsNove.AddDays(-1);

    [Fact]
    public async Task CA09_CadastrarDevolve201EPermiteAgendar()
    {
        var resposta = await Cadastrar(NovoPaciente());

        Assert.Equal(HttpStatusCode.Created, resposta.StatusCode);
        var paciente = await Ler<PacienteOutput>(resposta);
        Assert.Equal($"/api/pacientes/{paciente.Id}", resposta.Headers.Location!.ToString());
        Assert.Equal(("52998224725", "11912345678"), (paciente.Cpf, paciente.Telefone));
        await Agendar(new { PacienteId = paciente.Id, MedicoId = DadosIniciais.AnaSouzaId, Inicio = SegundaAsNove, Tipo = "PrimeiraConsulta" });
    }

    [Fact]
    public async Task CA10_CpfInvalidoDevolve422() =>
        Assert.Equal(HttpStatusCode.UnprocessableEntity, (await Cadastrar(NovoPaciente() with { Cpf = "529.982.247-24" })).StatusCode);

    [Fact]
    public async Task CA11_CpfDuplicadoDevolve409() =>
        Assert.Equal(HttpStatusCode.Conflict, (await Cadastrar(NovoPaciente() with { Cpf = "390.533.447-05" })).StatusCode);

    [Fact]
    public async Task CA12_SemContatoDevolve422() =>
        Assert.Equal(HttpStatusCode.UnprocessableEntity, (await Cadastrar(NovoPaciente() with { Telefone = null })).StatusCode);

    [Fact]
    public async Task CA13_ConvenioInativoDevolve422()
    {
        var carteirinha = new CarteirinhaInput(DadosIniciais.VidaPlenaId, "VP-1");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, (await Cadastrar(NovoPaciente() with { Carteirinha = carteirinha })).StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, (await Atualizar(DadosIniciais.CarlaMendesId, DadosDaCarla() with { Carteirinha = carteirinha })).StatusCode);
    }

    [Fact]
    public async Task CA14_AtualizacaoValeParaCobrancaELembrete()
    {
        var dados = DadosDaCarla() with
        {
            Telefone = null,
            Email = "carla.nova@exemplo.com",
            Carteirinha = new CarteirinhaInput(DadosIniciais.SaudeMaisId, "SM-555"),
        };
        Assert.Equal(HttpStatusCode.OK, (await Atualizar(DadosIniciais.CarlaMendesId, dados)).StatusCode);
        var consulta = await Agendar(PrimeiraConsulta(SegundaAsNove));
        Factory.AjustarRelogioPara(DomingoAsNove);

        await Cliente.PostAsync("/api/lembretes/envios", null);
        await ExecutarComSucesso(consulta.Id, "confirmacao");
        await RealizarComSucesso(consulta.Id);

        var enviada = Assert.Single(Factory.CaixaSaida.Enviadas);
        Assert.Equal(("Email", "carla.nova@exemplo.com"), (enviada.Canal, enviada.Para));
        var cobranca = await Ler<CobrancaOutput>(await Cliente.GetAsync($"/api/consultas/{consulta.Id}/cobranca?porConvenio=true"));
        Assert.Equal(150m, cobranca.Valor);
    }

    [Fact]
    public async Task CA15_BuscaPorParteDoNome()
    {
        var pela = await Ler<List<PacienteOutput>>(await Cliente.GetAsync("/api/pacientes?nome=mend"));
        var peloMedico = await Ler<List<PacienteOutput>>(await ClienteMedico(DadosIniciais.AnaSouzaId).GetAsync("/api/pacientes?nome=ROCHA"));

        Assert.Equal(["Carla Mendes"], pela.Select(paciente => paciente.Nome));
        Assert.Equal(["Elisa Rocha"], peloMedico.Select(paciente => paciente.Nome));
    }

    [Fact]
    public async Task ObterDevolveOPaciente()
    {
        var diego = await Ler<PacienteOutput>(await Cliente.GetAsync($"/api/pacientes/{DadosIniciais.DiegoAlvesId}"));

        Assert.Equal(("Diego Alves", "45317828791"), (diego.Nome, diego.Cpf));
        Assert.Equal(new CarteirinhaOutput(DadosIniciais.SaudeMaisId, "SM-000123"), diego.Carteirinha);
    }

    [Fact]
    public async Task PacienteInexistenteDevolve404()
    {
        Assert.Equal(HttpStatusCode.NotFound, (await Cliente.GetAsync($"/api/pacientes/{Guid.NewGuid()}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await Atualizar(Guid.NewGuid(), NovoPaciente())).StatusCode);
    }

    [Fact]
    public async Task MedicoNaoCadastraPaciente()
    {
        var resposta = await ClienteMedico(DadosIniciais.AnaSouzaId).PostAsJsonAsync("/api/pacientes", NovoPaciente(), Json);

        Assert.Equal(HttpStatusCode.Forbidden, resposta.StatusCode);
    }

    private static PacienteInput NovoPaciente() => new()
    {
        Nome = "Gabriela Nunes",
        Cpf = "529.982.247-25",
        Telefone = "(11) 91234-5678",
    };

    private static PacienteInput DadosDaCarla() => new()
    {
        Nome = "Carla Mendes",
        Cpf = "39053344705",
        Telefone = "11987654321",
        Email = "carla.mendes@example.com",
    };

    private Task<HttpResponseMessage> Cadastrar(PacienteInput paciente) => Cliente.PostAsJsonAsync("/api/pacientes", paciente, Json);

    private Task<HttpResponseMessage> Atualizar(Guid id, PacienteInput paciente) =>
        Cliente.PutAsJsonAsync($"/api/pacientes/{id}", paciente, Json);
}
