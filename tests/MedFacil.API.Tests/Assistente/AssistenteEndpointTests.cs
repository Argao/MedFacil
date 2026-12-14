using System.Net;
using System.Net.Http.Json;
using MedFacil.API.Tests.Infraestrutura;
using MedFacil.Application.Assistente;
using MedFacil.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;

namespace MedFacil.API.Tests.Assistente;

public class AssistenteEndpointTests : ApiTestBase
{
    private const string TelefoneDaCarla = "11987654321";

    private static readonly DateTime SextaAsDezesseteEMeia = new(2026, 12, 4, 17, 30, 0);

    [Fact]
    public async Task CA01_ConfirmoPeloWebhookConfirmaARespostaChegaNoWhatsApp()
    {
        var consulta = await Agendar(PrimeiraConsulta(SegundaAsNove));

        var resposta = await Mensagem("Confirmo, estarei lá");

        Assert.Equal(("Encerrada", false), (resposta.Etapa, resposta.Encaminhada));
        Assert.Equal("Confirmada", SituacaoNoBanco(consulta.Id));
        var enviada = Assert.Single(Factory.CaixaSaida.Enviadas);
        Assert.Equal(("WhatsApp", "+5511987654321"), (enviada.Canal, enviada.Para));
        Assert.Contains("Consulta confirmada para 07/12/2026 às 09:00", enviada.Conteudo);
    }

    [Fact]
    public async Task CA02_CancelarComTresDiasCancela()
    {
        var consulta = await Agendar(PrimeiraConsulta(SegundaAsNove));

        var resposta = await Mensagem("Quero cancelar");

        Assert.Equal("Encerrada", resposta.Etapa);
        Assert.Equal("Cancelada", SituacaoNoBanco(consulta.Id));
    }

    [Fact]
    public async Task CA03_CancelarComDezHorasEncaminha()
    {
        var consulta = await Agendar(PrimeiraConsulta(SextaAsDezesseteEMeia));

        var resposta = await Mensagem("Quero cancelar");

        Assert.True(resposta.Encaminhada);
        Assert.Contains("24 horas", resposta.MotivoEncaminhamento);
        Assert.Equal("Agendada", SituacaoNoBanco(consulta.Id));
    }

    [Fact]
    public async Task CA04_RemarcarOfereceTresHorarios()
    {
        await Agendar(PrimeiraConsulta(SegundaAsNove));

        var resposta = await Mensagem("Preciso remarcar");

        Assert.Equal("AguardandoEscolha", resposta.Etapa);
        Assert.Contains("1) 04/12/2026 às 08:30; 2) 04/12/2026 às 09:00; 3) 04/12/2026 às 09:30", resposta.Resposta);
    }

    [Fact]
    public async Task CA05_EscolherOSegundoRemarca()
    {
        var consulta = await Agendar(PrimeiraConsulta(SegundaAsNove));
        await Mensagem("Preciso remarcar");

        var resposta = await Mensagem("2");

        Assert.Equal("Encerrada", resposta.Etapa);
        var conversa = await Conversa(resposta.ConversaId);
        var remarcacao = Assert.Single(conversa.Acoes, acao => acao.Tipo == "Remarcacao");
        Assert.Equal((SegundaAsNove, MedFacilApiFactory.SextaAsOito.AddHours(1)), (remarcacao.InicioAnterior, remarcacao.InicioNovo));
        Assert.Equal(MedFacilApiFactory.SextaAsOito.AddHours(1), InicioNoBanco(consulta.Id));
    }

    [Fact]
    public async Task CA07_MensagemAmbiguaEncaminha()
    {
        var consulta = await Agendar(PrimeiraConsulta(SegundaAsNove));

        var resposta = await Mensagem("talvez, não sei");

        Assert.Equal(("Encaminhada", true), (resposta.Etapa, resposta.Encaminhada));
        Assert.Null(resposta.Resposta);
        Assert.Equal("Agendada", SituacaoNoBanco(consulta.Id));
        Assert.Empty(Factory.CaixaSaida.Enviadas);
    }

    [Fact]
    public async Task CA08_TelefoneDesconhecidoEncaminha()
    {
        var resposta = await Mensagem("Confirmo", "(31) 90000-0000");

        Assert.True(resposta.Encaminhada);
        Assert.Equal("O telefone não é de nenhum paciente cadastrado.", resposta.MotivoEncaminhamento);
    }

    [Fact]
    public async Task CorpoSemTextoDevolve400()
    {
        var resposta = await ClienteMensagens.PostAsJsonAsync("/api/assistente/mensagens", new { Telefone = TelefoneDaCarla }, Json);

        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
    }

    private Task<RespostaAssistenteOutput> Mensagem(string texto) => Mensagem(texto, TelefoneDaCarla);

    private async Task<RespostaAssistenteOutput> Mensagem(string texto, string telefone)
    {
        var resposta = await ClienteMensagens.PostAsJsonAsync("/api/assistente/mensagens", new { Telefone = telefone, Texto = texto }, Json);
        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        return await Ler<RespostaAssistenteOutput>(resposta);
    }

    private async Task<ConversaOutput> Conversa(Guid id) => await Ler<ConversaOutput>(await Cliente.GetAsync($"/api/conversas/{id}"));

    private DateTime InicioNoBanco(Guid consultaId)
    {
        using var scope = Factory.Services.CreateScope();
        var contexto = scope.ServiceProvider.GetRequiredService<MedFacilDbContext>();
        return contexto.Consultas.Single(consulta => consulta.Id == consultaId).Periodo.Inicio;
    }
}
