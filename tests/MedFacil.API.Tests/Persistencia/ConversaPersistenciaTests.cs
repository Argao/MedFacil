using MedFacil.Application.Assistente;
using MedFacil.Domain.Assistente;
using MedFacil.Domain.Assistente.Etapas;
using MedFacil.Domain.Consultas;
using MedFacil.Infrastructure.Persistence;
using MedFacil.Infrastructure.Queries;
using MedFacil.Infrastructure.Repositories;
using Microsoft.Extensions.Time.Testing;

namespace MedFacil.API.Tests.Persistencia;

public sealed class ConversaPersistenciaTests : IDisposable
{
    private const string TelefoneDaCarla = "11987654321";

    private static readonly DateTime SextaAsOito = new(2026, 12, 4, 8, 0, 0);

    private static readonly DateTime SegundaAsNove = ConsultasDeTeste.SegundaAsNove;

    private readonly BancoEmMemoria _banco = new();

    [Fact]
    public async Task ConversaSalvaEhRecarregadaComMensagensHorariosEAcoes()
    {
        var consulta = await SalvarConsultaDaCarla(SegundaAsNove);
        var conversa = ConversaSobre(consulta);
        await Adicionar(conversa);
        await Alterar(conversa.Id, carregada =>
        {
            carregada.ReceberMensagem("Quero remarcar", SextaAsOito);
            carregada.OferecerHorarios([SextaAsOito.AddHours(1), SextaAsOito.AddHours(2)], SextaAsOito);
            carregada.Responder("Escolha um horário.", SextaAsOito);
        });

        using var contexto = _banco.NovoContexto();
        var recarregada = (await new ConversaAgendamentoRepository(contexto).ObterPorId(conversa.Id))!;

        Assert.Same(EtapasConversa.AguardandoEscolha, recarregada.Etapa);
        Assert.Equal("Dra. Ana Souza", recarregada.Resumo!.MedicoNome);
        Assert.Equal([AutorMensagem.Paciente, AutorMensagem.Assistente], recarregada.Mensagens.Select(mensagem => mensagem.Autor));
        Assert.Equal(SextaAsOito.AddHours(2), recarregada.HorarioEscolhido(2));
        var acao = Assert.Single(recarregada.Acoes);
        Assert.Equal((TipoAcao.OfertaHorarios, consulta.Id), (acao.Tipo, acao.ConsultaId));
    }

    [Fact]
    public async Task AcaoDesfeitaEhRecarregadaComADataDoDesfazimento()
    {
        var consulta = await SalvarConsultaDaCarla(SegundaAsNove);
        var conversa = ConversaSobre(consulta);
        var acao = new AcaoAssistente { Tipo = TipoAcao.Confirmacao, ExecutadaEm = SextaAsOito, ConsultaId = consulta.Id };
        conversa.Concluir(acao, "Confirmada.");
        await Adicionar(conversa);

        await Alterar(conversa.Id, carregada => carregada.MarcarAcaoDesfeita(acao.Id, SextaAsOito.AddHours(1)));

        using var contexto = _banco.NovoContexto();
        var recarregada = (await new ConversaAgendamentoRepository(contexto).ObterPorId(conversa.Id))!;
        Assert.Equal(SextaAsOito.AddHours(1), recarregada.Acao(acao.Id).DesfeitaEm);
    }

    [Fact]
    public async Task ObterEmAndamentoDoTelefoneIgnoraEncerradas()
    {
        var consulta = await SalvarConsultaDaCarla(SegundaAsNove);
        var encerrada = ConversaSobre(consulta);
        encerrada.Concluir(new AcaoAssistente { Tipo = TipoAcao.Confirmacao, ExecutadaEm = SextaAsOito }, "Ok");
        await Adicionar(encerrada);
        var encaminhada = ConversaSobre(consulta);
        encaminhada.Encaminhar("Mensagem não compreendida.", SextaAsOito);
        await Adicionar(encaminhada);

        using var contexto = _banco.NovoContexto();
        var repositorio = new ConversaAgendamentoRepository(contexto);

        Assert.Equal(encaminhada.Id, (await repositorio.ObterEmAndamentoDoTelefone(TelefoneDaCarla))!.Id);
        Assert.Null(await repositorio.ObterEmAndamentoDoTelefone("21900000000"));
    }

    [Fact]
    public async Task ConsultaAlvoQueryEncontraProximaConsultaAtivaPeloTelefone()
    {
        var cancelada = await SalvarConsultaDaCarla(SegundaAsNove);
        await AlterarConsulta(cancelada.Id, consulta => consulta.Cancelar(SextaAsOito));
        var proxima = await SalvarConsultaDaCarla(SegundaAsNove.AddDays(1));
        await SalvarConsultaDaCarla(SegundaAsNove.AddDays(2));

        var alvo = await ConsultaAlvo(TelefoneDaCarla);

        Assert.Equal((DadosIniciais.CarlaMendesId, proxima.Id), (alvo!.PacienteId, alvo.ConsultaId));
        Assert.Equal(("Carla Mendes", "Dra. Ana Souza"), (alvo.Resumo!.PacienteNome, alvo.Resumo.MedicoNome));
        Assert.Equal((DadosIniciais.AnaSouzaId, SegundaAsNove.AddDays(1)), (alvo.Resumo.MedicoId, alvo.Resumo.InicioConsulta));
    }

    [Fact]
    public async Task ConsultaAlvoQueryNormalizaOTelefone()
    {
        await SalvarConsultaDaCarla(SegundaAsNove);

        Assert.Equal(DadosIniciais.CarlaMendesId, (await ConsultaAlvo("+55 (11) 98765-4321"))!.PacienteId);
    }

    [Fact]
    public async Task PacienteSemConsultaAtivaVemSemResumo()
    {
        var alvo = await ConsultaAlvo("21998765432");

        Assert.Equal(DadosIniciais.ElisaRochaId, alvo!.PacienteId);
        Assert.Null(alvo.ConsultaId);
        Assert.Null(alvo.Resumo);
    }

    [Fact]
    public async Task TelefoneDesconhecidoNaoTemAlvo() => Assert.Null(await ConsultaAlvo("31900000000"));

    [Fact]
    public async Task CA17_HistoricoFaltasContaSoOsUltimosDozeMeses()
    {
        await SalvarFaltaDaCarla(new DateTime(2025, 12, 1, 9, 0, 0));
        await SalvarFaltaDaCarla(new DateTime(2026, 6, 1, 9, 0, 0));

        Assert.False(await Historico().TemHistoricoDeFaltas(DadosIniciais.CarlaMendesId));

        await SalvarFaltaDaCarla(new DateTime(2026, 11, 2, 9, 0, 0));

        Assert.True(await Historico().TemHistoricoDeFaltas(DadosIniciais.CarlaMendesId));
        var alerta = Assert.Single(await Historico().ListarAlertas());
        Assert.Equal((DadosIniciais.CarlaMendesId, "Carla Mendes", 2), (alerta.PacienteId, alerta.PacienteNome, alerta.Faltas));
    }

    [Fact]
    public async Task ConversaQueryFiltraPorEtapa()
    {
        var consulta = await SalvarConsultaDaCarla(SegundaAsNove);
        var encaminhada = ConversaSobre(consulta);
        encaminhada.Encaminhar("Mensagem não compreendida.", SextaAsOito);
        await Adicionar(encaminhada);
        await Adicionar(ConversaSobre(consulta));

        using var contexto = _banco.NovoContexto();
        var query = new ConversaQuery(contexto);

        Assert.Equal(encaminhada.Id, Assert.Single(await query.Listar(new FiltroConversas("Encaminhada"))).Id);
        Assert.Equal(2, (await query.Listar(new FiltroConversas(null))).Count);
        Assert.Equal("Encaminhada", (await query.Obter(encaminhada.Id))!.Etapa);
    }

    public void Dispose() => _banco.Dispose();

    private static ConversaAgendamento ConversaSobre(Consulta consulta) => ConversaAgendamento.Abrir(new DadosAberturaConversa
    {
        Telefone = TelefoneDaCarla,
        AbertaEm = SextaAsOito,
        PacienteId = consulta.PacienteId,
        ConsultaId = consulta.Id,
        Resumo = new ResumoConsulta
        {
            PacienteNome = "Carla Mendes",
            MedicoId = consulta.MedicoId,
            MedicoNome = "Dra. Ana Souza",
            InicioConsulta = consulta.Periodo.Inicio,
        },
    });

    private async Task<ConsultaAlvo?> ConsultaAlvo(string telefone)
    {
        using var contexto = _banco.NovoContexto();
        return await new ConsultaAlvoQuery(contexto).ProximaDoTelefone(new TelefoneEmData(telefone, SextaAsOito));
    }

    private HistoricoFaltasQuery Historico() =>
        new(_banco.NovoContexto(), new FakeTimeProvider(new DateTimeOffset(SextaAsOito, TimeSpan.Zero)));

    private async Task<Consulta> SalvarConsultaDaCarla(DateTime inicio)
    {
        using var contexto = _banco.NovoContexto();
        var consulta = await ConsultasDeTeste.PrimeiraConsulta(contexto, new DadosAgendamento
        {
            PacienteId = DadosIniciais.CarlaMendesId,
            MedicoId = DadosIniciais.AnaSouzaId,
            Inicio = inicio,
            Tipo = TipoConsulta.PrimeiraConsulta,
        });
        await new ConsultaRepository(contexto).Adicionar(consulta);
        return consulta;
    }

    private async Task SalvarFaltaDaCarla(DateTime inicio)
    {
        var consulta = await SalvarConsultaDaCarla(inicio);
        await AlterarConsulta(consulta.Id, carregada => carregada.RegistrarFalta());
    }

    private async Task AlterarConsulta(Guid id, Action<Consulta> alteracao)
    {
        using var contexto = _banco.NovoContexto();
        var repositorio = new ConsultaRepository(contexto);
        var consulta = (await repositorio.ObterPorId(id))!;
        alteracao(consulta);
        await repositorio.Atualizar(consulta);
    }

    private async Task Adicionar(ConversaAgendamento conversa)
    {
        using var contexto = _banco.NovoContexto();
        await new ConversaAgendamentoRepository(contexto).Adicionar(conversa);
    }

    private async Task Alterar(Guid id, Action<ConversaAgendamento> alteracao)
    {
        using var contexto = _banco.NovoContexto();
        var repositorio = new ConversaAgendamentoRepository(contexto);
        var conversa = (await repositorio.ObterPorId(id))!;
        alteracao(conversa);
        await repositorio.Atualizar(conversa);
    }
}
