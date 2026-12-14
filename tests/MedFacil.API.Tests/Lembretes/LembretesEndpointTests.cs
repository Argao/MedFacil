using System.Net;
using System.Net.Http.Json;
using MedFacil.API.Tests.Infraestrutura;
using MedFacil.Application.Lembretes;
using MedFacil.Infrastructure.Notificacoes.Simulacao;
using MedFacil.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;

namespace MedFacil.API.Tests.Lembretes;

public class LembretesEndpointTests : ApiTestBase
{
    private static readonly DateTime DomingoAsNove = SegundaAsNove.AddHours(-24);

    private static readonly DateTime TercaAsDez = new(2026, 12, 8, 10, 0, 0);

    [Fact]
    public async Task CA01_AgendarProgramaLembreteVinteEQuatroHorasAntes()
    {
        var consulta = await Agendar(PrimeiraConsulta(SegundaAsNove));

        Assert.Equal(("Pendente", DomingoAsNove), Assert.Single(LembretesDa(consulta.Id)));
    }

    [Fact]
    public async Task CA02_AgendarParaHojeProgramaParaAgora()
    {
        var segundaAsOito = SegundaAsNove.AddHours(-1);
        Factory.AjustarRelogioPara(segundaAsOito);

        var consulta = await Agendar(PrimeiraConsulta(SegundaAsNove.AddHours(6)));

        Assert.Equal(("Pendente", segundaAsOito), Assert.Single(LembretesDa(consulta.Id)));
    }

    [Fact]
    public async Task CA03_RemarcarCancelaEProgramaNovoLembrete()
    {
        var consulta = await Agendar(PrimeiraConsulta(SegundaAsNove));

        var resposta = await Cliente.PostAsJsonAsync($"/api/consultas/{consulta.Id}/remarcacao", new { NovoInicio = TercaAsDez }, Json);

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        Assert.Equal([("Cancelado", DomingoAsNove), ("Pendente", TercaAsDez.AddHours(-24))], LembretesDa(consulta.Id));
    }

    [Fact]
    public async Task CA04_CancelarCancelaOLembrete()
    {
        var consulta = await Agendar(PrimeiraConsulta(SegundaAsNove));

        await ExecutarComSucesso(consulta.Id, "cancelamento");

        Assert.Equal(("Cancelado", DomingoAsNove), Assert.Single(LembretesDa(consulta.Id)));
    }

    [Fact]
    public async Task CA05_FaltaCancelaOLembrete()
    {
        var consulta = await Agendar(PrimeiraConsulta(SegundaAsNove));

        await ExecutarComSucesso(consulta.Id, "falta");

        Assert.Equal(("Cancelado", DomingoAsNove), Assert.Single(LembretesDa(consulta.Id)));
    }

    [Fact]
    public async Task CA06_EnvioComRelogioAdiantadoEntregaWhatsAppEEmail()
    {
        var consulta = await Agendar(PrimeiraConsulta(SegundaAsNove));
        Factory.AjustarRelogioPara(DomingoAsNove);

        await Enviar();

        var notificacoes = await Ler<List<NotificacaoSimulada>>(await Cliente.GetAsync("/api/notificacoes/simuladas"));
        var texto = "Olá, Carla! Lembrete da sua consulta com Dra. Ana Souza em 07/12/2026 às 09:00.";
        Assert.Equal(["Email", "WhatsApp"], notificacoes.Select(notificacao => notificacao.Canal).Order());
        Assert.Contains(notificacoes, notificacao => notificacao.Para == "+5511987654321" && notificacao.Conteudo.Contains(texto));
        Assert.Contains(notificacoes, notificacao => notificacao.Para == "carla.mendes@example.com");
        Assert.Equal(("Enviado", DomingoAsNove), Assert.Single(LembretesDa(consulta.Id)));
    }

    [Fact]
    public async Task CA07_PacienteSoComEmailRecebeSoEmail()
    {
        await Agendar(new
        {
            PacienteId = DadosIniciais.DiegoAlvesId,
            MedicoId = DadosIniciais.AnaSouzaId,
            Inicio = SegundaAsNove,
            Tipo = "PrimeiraConsulta",
        });
        Factory.AjustarRelogioPara(DomingoAsNove);

        await Enviar();

        var enviada = Assert.Single(Factory.CaixaSaida.Enviadas);
        Assert.Equal(("Email", "diego.alves@example.com"), (enviada.Canal, enviada.Para));
    }

    [Fact]
    public async Task CA08_EnvioAntesDaHoraNaoEntregaNada()
    {
        var consulta = await Agendar(PrimeiraConsulta(SegundaAsNove));
        Factory.AjustarRelogioPara(DomingoAsNove.AddMinutes(-1));

        Assert.Equal(new EnvioLembretesOutput(0), await Enviar());
        Assert.Empty(Factory.CaixaSaida.Enviadas);
        Assert.Equal("Pendente", Assert.Single(LembretesDa(consulta.Id)).Situacao);
    }

    [Fact]
    public async Task CA09_SegundoEnvioNaoReenvia()
    {
        await Agendar(PrimeiraConsulta(SegundaAsNove));
        Factory.AjustarRelogioPara(DomingoAsNove);
        await Enviar();

        Assert.Equal(new EnvioLembretesOutput(0), await Enviar());
        Assert.Equal(2, Factory.CaixaSaida.Enviadas.Count);
    }

    [Fact]
    public async Task CA11_EnvioDevolveQuantidade()
    {
        await Agendar(PrimeiraConsulta(SegundaAsNove));
        await Agendar(PrimeiraConsulta(SegundaAsNove.AddHours(1)));
        Factory.AjustarRelogioPara(SegundaAsNove);

        Assert.Equal(new EnvioLembretesOutput(2), await Enviar());
    }

    private async Task<EnvioLembretesOutput> Enviar()
    {
        var resposta = await Cliente.PostAsync("/api/lembretes/envios", null);
        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        return await Ler<EnvioLembretesOutput>(resposta);
    }

    private List<(string Situacao, DateTime EnviarEm)> LembretesDa(Guid consultaId)
    {
        using var scope = Factory.Services.CreateScope();
        var contexto = scope.ServiceProvider.GetRequiredService<MedFacilDbContext>();
        return contexto.Lembretes
            .Where(lembrete => lembrete.ConsultaId == consultaId)
            .AsEnumerable()
            .OrderBy(lembrete => lembrete.EnviarEm)
            .Select(lembrete => (lembrete.Situacao.Nome, lembrete.EnviarEm))
            .ToList();
    }
}
