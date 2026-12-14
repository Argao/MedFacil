using System.Net;
using MedFacil.API.Tests.Infraestrutura;
using MedFacil.Application.Agendamento;
using MedFacil.Domain.Consultas;
using MedFacil.Infrastructure.Persistence;

namespace MedFacil.API.Tests.Consultas;

public class AgendarConsultaEndpointTests : ApiTestBase
{
    [Fact]
    public async Task CA01_PostConsultasDevolve201ComSituacaoAgendada()
    {
        var resposta = await PostAgendar(PrimeiraConsulta(SegundaAsNove));

        Assert.Equal(HttpStatusCode.Created, resposta.StatusCode);
        var consulta = await Ler<ConsultaOutput>(resposta);
        Assert.Equal("Agendada", consulta.Situacao);
        Assert.Equal(TipoConsulta.PrimeiraConsulta, consulta.Tipo);
        Assert.Equal(SegundaAsNove.AddMinutes(30), consulta.Fim);
    }

    [Fact]
    public async Task CA02_ConflitoDeHorarioDevolve409()
    {
        await Agendar(PrimeiraConsulta(SegundaAsNove));

        var resposta = await PostAgendar(PrimeiraConsulta(SegundaAsNove.AddMinutes(15)));

        Assert.Equal(HttpStatusCode.Conflict, resposta.StatusCode);
    }

    [Fact]
    public async Task CA03_ForaDoExpedienteDevolve422()
    {
        var resposta = await PostAgendar(PrimeiraConsulta(SegundaAsNove.AddHours(4)));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, resposta.StatusCode);
    }

    [Fact]
    public async Task CA04_PacienteNaoCadastradoDevolve404()
    {
        var corpo = new { PacienteId = Guid.NewGuid(), MedicoId = DadosIniciais.AnaSouzaId, Inicio = SegundaAsNove, Tipo = "PrimeiraConsulta" };

        var resposta = await PostAgendar(corpo);

        Assert.Equal(HttpStatusCode.NotFound, resposta.StatusCode);
    }

    [Fact]
    public async Task CA05_HorarioNoPassadoDevolve422()
    {
        Factory.AjustarRelogioPara(SegundaAsNove.AddHours(1));

        var resposta = await PostAgendar(PrimeiraConsulta(SegundaAsNove));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, resposta.StatusCode);
    }

    [Fact]
    public async Task CA06_RetornoDeConsultaNaoRealizadaDevolve422()
    {
        var origem = await Agendar(PrimeiraConsulta(SegundaAsNove));
        var retorno = new
        {
            PacienteId = DadosIniciais.CarlaMendesId,
            MedicoId = DadosIniciais.AnaSouzaId,
            Inicio = SegundaAsNove.AddDays(1),
            Tipo = "Retorno",
            ConsultaOrigemId = origem.Id,
        };

        var resposta = await PostAgendar(retorno);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, resposta.StatusCode);
    }

    [Fact]
    public async Task CA16_HorarioDeConsultaCanceladaAceitaNovoAgendamento()
    {
        var cancelada = await Agendar(PrimeiraConsulta(SegundaAsNove));
        await ExecutarComSucesso(cancelada.Id, "cancelamento");

        var resposta = await PostAgendar(PrimeiraConsulta(SegundaAsNove));

        Assert.Equal(HttpStatusCode.Created, resposta.StatusCode);
    }

    [Fact]
    public async Task TipoDesconhecidoDevolve400()
    {
        var corpo = new { PacienteId = DadosIniciais.CarlaMendesId, MedicoId = DadosIniciais.AnaSouzaId, Inicio = SegundaAsNove, Tipo = "Encaixe" };

        var resposta = await PostAgendar(corpo);

        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
    }
}
