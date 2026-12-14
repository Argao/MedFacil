using System.Net;
using System.Net.Http.Json;
using MedFacil.API.Tests.Infraestrutura;
using MedFacil.Application.Agendamento;

namespace MedFacil.API.Tests.Consultas;

public class CicloConsultaEndpointTests : ApiTestBase
{
    private static readonly DateTime TercaAsDez = new(2026, 12, 8, 10, 0, 0);

    [Fact]
    public async Task CA07_ConfirmacaoDevolve200Confirmada()
    {
        var consulta = await Agendar(PrimeiraConsulta(SegundaAsNove));

        var confirmada = await ExecutarComSucesso(consulta.Id, "confirmacao");

        Assert.Equal("Confirmada", confirmada.Situacao);
    }

    [Fact]
    public async Task CA08_RemarcacaoDeConfirmadaDevolveAgendadaNoNovoHorario()
    {
        var consulta = await Agendar(PrimeiraConsulta(SegundaAsNove));
        await ExecutarComSucesso(consulta.Id, "confirmacao");

        var resposta = await Remarcar(consulta.Id);

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        var remarcada = await Ler<ConsultaOutput>(resposta);
        Assert.Equal("Agendada", remarcada.Situacao);
        Assert.Equal(TercaAsDez, remarcada.Inicio);
    }

    [Fact]
    public async Task CA09_CancelamentoCom48HorasDevolveCancelada()
    {
        var consulta = await Agendar(PrimeiraConsulta(SegundaAsNove));
        Factory.AjustarRelogioPara(SegundaAsNove.AddHours(-48));

        var cancelada = await ExecutarComSucesso(consulta.Id, "cancelamento");

        Assert.Equal("Cancelada", cancelada.Situacao);
    }

    [Fact]
    public async Task CA10_CancelamentoCom10HorasDevolveFalta()
    {
        var consulta = await Agendar(PrimeiraConsulta(SegundaAsNove));
        Factory.AjustarRelogioPara(SegundaAsNove.AddHours(-10));

        var cancelada = await ExecutarComSucesso(consulta.Id, "cancelamento");

        Assert.Equal("Falta", cancelada.Situacao);
    }

    [Fact]
    public async Task CA11_RealizacaoDeConfirmadaDevolveRealizada()
    {
        var consulta = await Agendar(PrimeiraConsulta(SegundaAsNove));
        await ExecutarComSucesso(consulta.Id, "confirmacao");

        var realizada = await RealizarComSucesso(consulta.Id);

        Assert.Equal("Realizada", realizada.Situacao);
    }

    [Theory]
    [InlineData("confirmacao")]
    [InlineData("cancelamento")]
    [InlineData("falta")]
    public async Task CA12_AcaoEmConsultaCanceladaDevolve422ESituacaoNaoMuda(string acao)
    {
        var consulta = await Agendar(PrimeiraConsulta(SegundaAsNove));
        await ExecutarComSucesso(consulta.Id, "cancelamento");

        var resposta = await Executar(consulta.Id, acao);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, resposta.StatusCode);
        Assert.Equal("Cancelada", SituacaoNoBanco(consulta.Id));
    }

    [Fact]
    public async Task CA12_RemarcacaoDeConsultaRealizadaDevolve422()
    {
        var consulta = await Agendar(PrimeiraConsulta(SegundaAsNove));
        await ExecutarComSucesso(consulta.Id, "confirmacao");
        await RealizarComSucesso(consulta.Id);

        var resposta = await Remarcar(consulta.Id);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, resposta.StatusCode);
        Assert.Equal("Realizada", SituacaoNoBanco(consulta.Id));
    }

    [Fact]
    public async Task CA13_RealizacaoDeAgendadaDevolve422()
    {
        var consulta = await Agendar(PrimeiraConsulta(SegundaAsNove));

        var resposta = await ExecutarRealizacao(consulta.Id);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, resposta.StatusCode);
        Assert.Equal("Agendada", SituacaoNoBanco(consulta.Id));
    }

    [Fact]
    public async Task CA15_RemarcacaoCom10HorasDevolveFalta()
    {
        var consulta = await Agendar(PrimeiraConsulta(SegundaAsNove));
        await ExecutarComSucesso(consulta.Id, "confirmacao");
        Factory.AjustarRelogioPara(SegundaAsNove.AddHours(-10));

        var remarcada = await Ler<ConsultaOutput>(await Remarcar(consulta.Id));

        Assert.Equal("Falta", remarcada.Situacao);
        Assert.Equal(SegundaAsNove, remarcada.Inicio);
    }

    [Fact]
    public async Task FaltaDevolve200Falta()
    {
        var consulta = await Agendar(PrimeiraConsulta(SegundaAsNove));

        var comFalta = await ExecutarComSucesso(consulta.Id, "falta");

        Assert.Equal("Falta", comFalta.Situacao);
    }

    [Theory]
    [InlineData("confirmacao")]
    [InlineData("cancelamento")]
    [InlineData("falta")]
    public async Task ConsultaInexistenteDevolve404(string acao)
    {
        var resposta = await Executar(Guid.NewGuid(), acao);

        Assert.Equal(HttpStatusCode.NotFound, resposta.StatusCode);
    }

    [Fact]
    public async Task RealizacaoDeConsultaInexistenteDevolve404() =>
        Assert.Equal(HttpStatusCode.NotFound, (await ExecutarRealizacao(Guid.NewGuid())).StatusCode);

    [Fact]
    public async Task CA12_RealizacaoDeConsultaCanceladaDevolve422()
    {
        var consulta = await Agendar(PrimeiraConsulta(SegundaAsNove));
        await ExecutarComSucesso(consulta.Id, "cancelamento");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, (await ExecutarRealizacao(consulta.Id)).StatusCode);
        Assert.Equal("Cancelada", SituacaoNoBanco(consulta.Id));
    }

    [Fact]
    public async Task RemarcacaoDeConsultaInexistenteDevolve404()
    {
        var resposta = await Remarcar(Guid.NewGuid());

        Assert.Equal(HttpStatusCode.NotFound, resposta.StatusCode);
    }

    private Task<HttpResponseMessage> Remarcar(Guid consultaId) =>
        Cliente.PostAsJsonAsync($"/api/consultas/{consultaId}/remarcacao", new { NovoInicio = TercaAsDez }, Json);
}
