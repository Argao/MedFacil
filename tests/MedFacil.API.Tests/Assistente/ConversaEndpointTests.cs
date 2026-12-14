using System.Net;
using System.Net.Http.Json;
using MedFacil.API.Tests.Infraestrutura;
using MedFacil.Application.Assistente;
using MedFacil.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;

namespace MedFacil.API.Tests.Assistente;

public class ConversaEndpointTests : ApiTestBase
{
    private const string TelefoneDaCarla = "11987654321";

    private static readonly DateTime SextaAsDezesseteEQuarentaECinco = new(2026, 12, 4, 17, 45, 0);

    private static readonly DateTime TercaAsDez = new(2026, 12, 8, 10, 0, 0);

    [Fact]
    public async Task CA12_ListaSoAsEncaminhadas()
    {
        await Agendar(PrimeiraConsulta(SegundaAsNove));
        await Mensagem("Confirmo");
        var encaminhada = await Mensagem("talvez, não sei");

        var listadas = await Ler<List<ConversaOutput>>(await Cliente.GetAsync("/api/conversas?etapa=Encaminhada"));

        var listada = Assert.Single(listadas);
        Assert.Equal((encaminhada.ConversaId, "talvez, não sei"), (listada.Id, Assert.Single(listada.Mensagens).Texto));
        Assert.Equal("Encaminhamento", Assert.Single(listada.Acoes).Tipo);
        Assert.NotNull(listada.MotivoEncaminhamento);
    }

    [Fact]
    public async Task CA13_DesfazerConfirmacaoVoltaAAgendada()
    {
        var consulta = await Agendar(PrimeiraConsulta(SegundaAsNove));
        var conversa = await Mensagem("Confirmo");

        var acao = await DesfazerComSucesso(conversa.ConversaId, "Confirmacao");

        Assert.Equal("Agendada", SituacaoNoBanco(consulta.Id));
        Assert.Equal(MedFacilApiFactory.SextaAsOito, acao.DesfeitaEm);
    }

    [Fact]
    public async Task CA14_DesfazerRemarcacaoVoltaAoHorarioAnterior()
    {
        Factory.AjustarRelogioPara(SextaAsDezesseteEQuarentaECinco);
        var consulta = await Agendar(PrimeiraConsulta(SegundaAsNove));
        await Mensagem("Preciso remarcar");
        var conversa = await Mensagem("2");

        await DesfazerComSucesso(conversa.ConversaId, "Remarcacao");

        Assert.Equal(SegundaAsNove, ConsultasNoBanco().Single(item => item.Id == consulta.Id).Inicio);
    }

    [Fact]
    public async Task CA15_DesfazerCancelamentoCriaNovaConsulta()
    {
        var cancelada = await Agendar(PrimeiraConsulta(SegundaAsNove));
        var conversa = await Mensagem("Quero cancelar");

        await DesfazerComSucesso(conversa.ConversaId, "Cancelamento");

        var nova = Assert.Single(ConsultasNoBanco(), item => item.Id != cancelada.Id);
        Assert.Equal(("Agendada", SegundaAsNove), (nova.Situacao, nova.Inicio));
    }

    [Fact]
    public async Task CA16_DesfazerDuasVezesDevolve409()
    {
        await Agendar(PrimeiraConsulta(SegundaAsNove));
        var conversa = await Mensagem("Confirmo");
        var acao = await DesfazerComSucesso(conversa.ConversaId, "Confirmacao");

        var resposta = await Desfazer(conversa.ConversaId, acao.Id);

        Assert.Equal(HttpStatusCode.Conflict, resposta.StatusCode);
    }

    [Fact]
    public async Task CA17_AlertasDeFaltasListamOPaciente()
    {
        await RegistrarDuasFaltasDaCarla();
        await Agendar(PrimeiraConsulta(TercaAsDez));

        var conversa = await Mensagem("Oi");

        Assert.True(conversa.PacienteComHistoricoDeFaltas);
        var alertas = await Ler<List<AlertaFaltasOutput>>(await Cliente.GetAsync("/api/assistente/alertas-faltas"));
        var alerta = Assert.Single(alertas);
        Assert.Equal((DadosIniciais.CarlaMendesId, 2), (alerta.PacienteId, alerta.Faltas));
    }

    [Fact]
    public async Task ConversaInexistenteDevolve404()
    {
        Assert.Equal(HttpStatusCode.NotFound, (await Cliente.GetAsync($"/api/conversas/{Guid.NewGuid()}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await Desfazer(Guid.NewGuid(), Guid.NewGuid())).StatusCode);
    }

    private async Task RegistrarDuasFaltasDaCarla()
    {
        var primeira = await Agendar(PrimeiraConsulta(SegundaAsNove));
        var segunda = await Agendar(PrimeiraConsulta(SegundaAsNove.AddMinutes(30)));
        await ExecutarComSucesso(primeira.Id, "falta");
        await ExecutarComSucesso(segunda.Id, "falta");
    }

    private async Task<RespostaAssistenteOutput> Mensagem(string texto)
    {
        var resposta = await ClienteMensagens.PostAsJsonAsync("/api/assistente/mensagens", new { Telefone = TelefoneDaCarla, Texto = texto }, Json);
        return await Ler<RespostaAssistenteOutput>(resposta);
    }

    private async Task<AcaoOutput> DesfazerComSucesso(Guid conversaId, string tipo)
    {
        var conversa = await Ler<ConversaOutput>(await Cliente.GetAsync($"/api/conversas/{conversaId}"));
        var resposta = await Desfazer(conversaId, conversa.Acoes.Single(acao => acao.Tipo == tipo).Id);
        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        return await Ler<AcaoOutput>(resposta);
    }

    private Task<HttpResponseMessage> Desfazer(Guid conversaId, Guid acaoId) =>
        Cliente.PostAsync($"/api/conversas/{conversaId}/acoes/{acaoId}/desfazer", null);

    private List<(Guid Id, string Situacao, DateTime Inicio)> ConsultasNoBanco()
    {
        using var scope = Factory.Services.CreateScope();
        var contexto = scope.ServiceProvider.GetRequiredService<MedFacilDbContext>();
        return contexto.Consultas.AsEnumerable().Select(consulta => (consulta.Id, consulta.Situacao.Nome, consulta.Periodo.Inicio)).ToList();
    }
}
