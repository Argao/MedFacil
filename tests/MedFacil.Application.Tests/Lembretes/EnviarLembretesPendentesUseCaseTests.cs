using MedFacil.Application.Lembretes;
using MedFacil.Domain.Lembretes;
using MedFacil.Domain.Lembretes.Situacoes;
using MedFacil.Domain.Notificacoes;
using MedFacil.Domain.Notificacoes.Services;
using MedFacil.Domain.Pacientes;
using MedFacil.Domain.Tests.Fakes;

namespace MedFacil.Application.Tests.Lembretes;

public class EnviarLembretesPendentesUseCaseTests
{
    private static readonly DateTime SegundaAsNove = new(2026, 12, 7, 9, 0, 0);

    private static readonly DateTime DomingoAsNove = SegundaAsNove.AddHours(-24);

    private static readonly Contato TelefoneEEmail = Contato.Criar("11987654321", "carla@example.com");

    private readonly LembreteRepositoryFake _lembretes = new();

    private readonly MensagemLembreteQueryFake _mensagens = new();

    private readonly CanalNotificacaoFake _whatsApp = CanalNotificacaoFake.WhatsApp();

    private readonly CanalNotificacaoFake _email = CanalNotificacaoFake.Email();

    [Fact]
    public async Task CA06_EnviaComNomeMedicoDataEHorarioEMarcaEnviado()
    {
        var lembrete = PendentePara(TelefoneEEmail);

        await UseCase().Executar(DomingoAsNove);

        var esperada = new Notificacao(TelefoneEEmail, "Olá, Carla! Lembrete da sua consulta com Dra. Ana Souza em 07/12/2026 às 09:00.");
        Assert.Equal(esperada, Assert.Single(_whatsApp.Enviadas));
        Assert.Equal(esperada, Assert.Single(_email.Enviadas));
        Assert.Same(SituacoesLembrete.Enviado, lembrete.Situacao);
        Assert.Equal(DomingoAsNove, lembrete.EnviadoEm);
        Assert.Equal(1, _lembretes.Atualizacoes);
    }

    [Fact]
    public async Task CA07_PacienteSoComEmailRecebeSoEmail()
    {
        PendentePara(Contato.Criar(telefone: null, "carla@example.com"));

        await UseCase().Executar(DomingoAsNove);

        Assert.Empty(_whatsApp.Enviadas);
        Assert.Single(_email.Enviadas);
    }

    [Fact]
    public async Task CA08_LembreteNaoVencidoNaoEhEnviado()
    {
        var lembrete = PendentePara(TelefoneEEmail);

        var enviados = await UseCase().Executar(DomingoAsNove.AddMinutes(-1));

        Assert.Equal(0, enviados.Enviados);
        Assert.Empty(_whatsApp.Enviadas);
        Assert.Same(SituacoesLembrete.Pendente, lembrete.Situacao);
    }

    [Fact]
    public async Task CA09_LembreteJaEnviadoNaoEhReenviado()
    {
        PendentePara(TelefoneEEmail);
        await UseCase().Executar(DomingoAsNove);

        var segundoEnvio = await UseCase().Executar(DomingoAsNove.AddHours(1));

        Assert.Equal(0, segundoEnvio.Enviados);
        Assert.Single(_whatsApp.Enviadas);
    }

    [Fact]
    public async Task CA11_DevolveQuantosForamEnviados()
    {
        PendentePara(TelefoneEEmail);
        PendentePara(Contato.Criar(telefone: null, "diego@example.com"));

        var resultado = await UseCase().Executar(DomingoAsNove);

        Assert.Equal(new EnvioLembretesOutput(2), resultado);
    }

    [Fact]
    public async Task PacienteSemContatoEncerraOLembreteSemEnvio()
    {
        var lembrete = PendentePara(contato: null);

        var resultado = await UseCase().Executar(DomingoAsNove);

        Assert.Equal(0, resultado.Enviados);
        Assert.Same(SituacoesLembrete.Enviado, lembrete.Situacao);
        Assert.Empty(_whatsApp.Enviadas);
        Assert.Empty(_email.Enviadas);
    }

    private Lembrete PendentePara(Contato? contato)
    {
        var lembrete = LembreteProgramado();
        _lembretes.Com(lembrete);
        _mensagens.Com(lembrete.ConsultaId, new MensagemLembrete
        {
            PacienteNome = "Carla Mendes",
            MedicoNome = "Dra. Ana Souza",
            Inicio = SegundaAsNove,
            Contato = contato,
        });
        return lembrete;
    }

    private static Lembrete LembreteProgramado() => Lembrete.Programar(new ProgramacaoLembrete
    {
        ConsultaId = Guid.NewGuid(),
        InicioConsulta = SegundaAsNove,
        Agora = RelogioDeTeste.SextaAsOito,
    });

    private EnviarLembretesPendentesUseCase UseCase() =>
        new(_lembretes, new EnvioLembreteService(_mensagens, new NotificacaoService([_whatsApp, _email])));
}
