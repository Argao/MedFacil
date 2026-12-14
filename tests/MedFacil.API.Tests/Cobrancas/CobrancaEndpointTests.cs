using System.Net;
using System.Net.Http.Json;
using MedFacil.API.Tests.Infraestrutura;
using MedFacil.Application.Agendamento;
using MedFacil.Application.Cobrancas;
using MedFacil.Domain.Cobrancas;
using MedFacil.Domain.Pagamentos;
using MedFacil.Infrastructure.Persistence;

namespace MedFacil.API.Tests.Cobrancas;

public class CobrancaEndpointTests : ApiTestBase
{
    private static readonly DateTime TercaAsNove = SegundaAsNove.AddDays(1);

    [Fact]
    public async Task CA01_CobrancaParticularDevolveValorDeTabela()
    {
        var consulta = await RealizadaDe(DadosIniciais.CarlaMendesId);

        var cobranca = await Ler<CobrancaOutput>(await ObterCobranca(consulta.Id, porConvenio: false));

        Assert.Equal(new CobrancaOutput(300m, RegraCobranca.Particular), cobranca);
    }

    [Fact]
    public async Task CA02_RetornoEm20DiasDevolveZero()
    {
        var retorno = await RetornoGratuitoDe(DadosIniciais.CarlaMendesId);

        var cobranca = await Ler<CobrancaOutput>(await ObterCobranca(retorno.Id, porConvenio: false));

        Assert.Equal(new CobrancaOutput(0m, RegraCobranca.RetornoGratuito), cobranca);
    }

    [Fact]
    public async Task CA05_CobrancaPorConvenioDevolveValorDoConvenio()
    {
        var consulta = await RealizadaDe(DadosIniciais.DiegoAlvesId);

        var cobranca = await Ler<CobrancaOutput>(await ObterCobranca(consulta.Id, porConvenio: true));

        Assert.Equal(new CobrancaOutput(150m, RegraCobranca.Convenio), cobranca);
    }

    [Fact]
    public async Task CA06_ConvenioSemCarteirinhaDevolve422()
    {
        var consulta = await RealizadaDe(DadosIniciais.CarlaMendesId);

        var resposta = await ObterCobranca(consulta.Id, porConvenio: true);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, resposta.StatusCode);
    }

    [Fact]
    public async Task CA07_ConvenioInativoDevolve422()
    {
        var consulta = await RealizadaDe(DadosIniciais.ElisaRochaId);

        var resposta = await ObterCobranca(consulta.Id, porConvenio: true);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, resposta.StatusCode);
    }

    [Fact]
    public async Task CA08_ConsultaAgendadaDevolve422()
    {
        var consulta = await Agendar(PrimeiraConsulta(SegundaAsNove));

        var resposta = await ObterCobranca(consulta.Id, porConvenio: false);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, resposta.StatusCode);
    }

    [Fact]
    public async Task CA09_PagamentoPixDevolve201Pago()
    {
        var consulta = await RealizadaDe(DadosIniciais.CarlaMendesId);

        var resposta = await Pagar(consulta.Id, FormaPagamento.Pix);

        Assert.Equal(HttpStatusCode.Created, resposta.StatusCode);
        var pagamento = await Ler<PagamentoOutput>(resposta);
        Assert.Equal(300m, pagamento.Valor);
        Assert.Equal(SituacaoPagamento.Pago, pagamento.Situacao);
    }

    [Fact]
    public async Task CA10_PagamentoConvenioDevolve201AFaturar()
    {
        var consulta = await RealizadaDe(DadosIniciais.DiegoAlvesId);

        var resposta = await Pagar(consulta.Id, FormaPagamento.Convenio);

        Assert.Equal(HttpStatusCode.Created, resposta.StatusCode);
        var pagamento = await Ler<PagamentoOutput>(resposta);
        Assert.Equal(150m, pagamento.Valor);
        Assert.Equal(SituacaoPagamento.AFaturar, pagamento.Situacao);
    }

    [Fact]
    public async Task CA11_SegundoPagamentoDevolve409()
    {
        var consulta = await RealizadaDe(DadosIniciais.CarlaMendesId);
        await Pagar(consulta.Id, FormaPagamento.Pix);

        var resposta = await Pagar(consulta.Id, FormaPagamento.Dinheiro);

        Assert.Equal(HttpStatusCode.Conflict, resposta.StatusCode);
    }

    [Fact]
    public async Task CA12_PagamentoDeRetornoGratuitoDevolve422()
    {
        var retorno = await RetornoGratuitoDe(DadosIniciais.CarlaMendesId);

        var resposta = await Pagar(retorno.Id, FormaPagamento.Pix);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, resposta.StatusCode);
    }

    [Fact]
    public async Task ConsultaInexistenteDevolve404()
    {
        Assert.Equal(HttpStatusCode.NotFound, (await ObterCobranca(Guid.NewGuid(), porConvenio: false)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await Pagar(Guid.NewGuid(), FormaPagamento.Pix)).StatusCode);
    }

    private Task<HttpResponseMessage> ObterCobranca(Guid consultaId, bool porConvenio) =>
        Cliente.GetAsync($"/api/consultas/{consultaId}/cobranca?porConvenio={porConvenio}");

    private Task<HttpResponseMessage> Pagar(Guid consultaId, FormaPagamento forma) =>
        Cliente.PostAsJsonAsync($"/api/consultas/{consultaId}/pagamento", new { Forma = forma }, Json);

    private Task<ConsultaOutput> RealizadaDe(Guid pacienteId) => Realizar(new
    {
        PacienteId = pacienteId,
        MedicoId = DadosIniciais.AnaSouzaId,
        Inicio = TercaAsNove,
        Tipo = "PrimeiraConsulta",
    });

    private async Task<ConsultaOutput> RetornoGratuitoDe(Guid pacienteId)
    {
        var origem = await RealizadaDe(pacienteId);
        return await Realizar(new
        {
            PacienteId = pacienteId,
            MedicoId = DadosIniciais.AnaSouzaId,
            Inicio = TercaAsNove.AddDays(20),
            Tipo = "Retorno",
            ConsultaOrigemId = origem.Id,
        });
    }

    private async Task<ConsultaOutput> Realizar(object agendamento)
    {
        var consulta = await Agendar(agendamento);
        await ExecutarComSucesso(consulta.Id, "confirmacao");
        return await RealizarComSucesso(consulta.Id);
    }
}
