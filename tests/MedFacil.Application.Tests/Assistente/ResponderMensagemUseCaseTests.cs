using MedFacil.Application.Assistente;
using MedFacil.Domain.Assistente;
using MedFacil.Domain.Assistente.IA;
using MedFacil.Domain.Assistente.Services;
using MedFacil.Domain.Consultas;
using MedFacil.Domain.Consultas.Situacoes;
using MedFacil.Domain.Tests.Fakes;

namespace MedFacil.Application.Tests.Assistente;

public class ResponderMensagemUseCaseTests
{
    private const string Telefone = "11987654321";

    private readonly CenarioAssistente _cenario = new();

    private readonly ConversaAgendamentoRepositoryFake _conversas = new();

    private bool _temHistoricoDeFaltas;

    [Fact]
    public async Task CA01_ConfirmacaoSalvaConversaEncerradaComResposta()
    {
        var consulta = _cenario.Consulta(builder => builder);

        var resposta = await UseCase(AlvoPara(consulta), ServicoIAFake.Responde(IntencaoPaciente.Confirmar)).Executar(Mensagem("Confirmo"));

        Assert.Same(SituacoesConsulta.Confirmada, consulta.Situacao);
        Assert.Equal("Encerrada", resposta.Etapa);
        Assert.False(resposta.Encaminhada);
        Assert.Contains("confirmada", resposta.Resposta);
        Assert.Equal(resposta.ConversaId, Assert.Single(_conversas.Conversas).Id);
        Assert.Equal(1, _conversas.Atualizacoes);
    }

    [Fact]
    public async Task CA08_TelefoneDesconhecidoSalvaConversaEncaminhada()
    {
        var servico = ServicoIAFake.Responde(IntencaoPaciente.Confirmar);

        var resposta = await UseCase(alvo: null, servico).Executar(Mensagem("Confirmo"));

        Assert.True(resposta.Encaminhada);
        Assert.Null(resposta.Resposta);
        Assert.NotNull(resposta.MotivoEncaminhamento);
        Assert.Empty(servico.Contextos);
        Assert.Single(_conversas.Conversas);
    }

    [Fact]
    public async Task CA10_MensagemEmConversaEncaminhadaSoEhRegistrada()
    {
        var encaminhada = _cenario.ConversaSobre(_cenario.Consulta(builder => builder));
        encaminhada.Encaminhar("Mensagem não compreendida.", CenarioAssistente.SextaAsOito);
        _conversas.Com(encaminhada);
        var servico = ServicoIAFake.Responde(IntencaoPaciente.Confirmar);

        var resposta = await UseCase(alvo: null, servico).Executar(Mensagem("Alô?"));

        Assert.Equal(encaminhada.Id, resposta.ConversaId);
        Assert.Null(resposta.Resposta);
        Assert.Equal("Alô?", Assert.Single(encaminhada.Mensagens).Texto);
        Assert.Empty(servico.Contextos);
    }

    [Fact]
    public async Task CA17_PacienteComFaltasAbreConversaSinalizada()
    {
        var consulta = _cenario.Consulta(builder => builder);
        _temHistoricoDeFaltas = true;

        var resposta = await UseCase(AlvoPara(consulta), ServicoIAFake.Responde(IntencaoPaciente.Outro)).Executar(Mensagem("Oi"));

        Assert.True(resposta.PacienteComHistoricoDeFaltas);
    }

    [Fact]
    public async Task ConversaEncerradaAbreNovaConversa()
    {
        var consulta = _cenario.Consulta(builder => builder);
        var encerrada = _cenario.ConversaSobre(consulta);
        encerrada.Concluir(new AcaoAssistente { Tipo = TipoAcao.Confirmacao, ExecutadaEm = CenarioAssistente.SextaAsOito }, "Ok");
        _conversas.Com(encerrada);

        var resposta = await UseCase(AlvoPara(consulta), ServicoIAFake.Responde(IntencaoPaciente.Outro)).Executar(Mensagem("Oi de novo"));

        Assert.NotEqual(encerrada.Id, resposta.ConversaId);
        Assert.Equal(2, _conversas.Conversas.Count);
    }

    [Fact]
    public async Task TelefoneComFormatacaoEhNormalizado()
    {
        var resposta = await UseCase(alvo: null, ServicoIAFake.Responde(IntencaoPaciente.Outro))
            .Executar(new MensagemRecebida { Telefone = "+55 (11) 98765-4321", Texto = "Oi", RecebidaEm = CenarioAssistente.SextaAsOito });

        Assert.Equal(Telefone, _conversas.Conversas.Single(conversa => conversa.Id == resposta.ConversaId).Telefone);
    }

    private ConsultaAlvo AlvoPara(Consulta consulta) => new()
    {
        PacienteId = _cenario.PacienteId,
        ConsultaId = consulta.Id,
        Resumo = new ResumoConsulta
        {
            PacienteNome = "Carla Mendes",
            MedicoId = _cenario.Medico.Id,
            MedicoNome = "Dra. Ana Souza",
            InicioConsulta = consulta.Periodo.Inicio,
        },
    };

    private ResponderMensagemUseCase UseCase(ConsultaAlvo? alvo, ServicoIAFake servico)
    {
        var abertura = new AberturaConversaService(new ConsultaAlvoQueryFake(alvo), new HistoricoFaltasQueryFake(_temHistoricoDeFaltas));
        return new ResponderMensagemUseCase(new ConversaService(_conversas, abertura), new AssistenteAgendamento(servico, _cenario.Tratamentos));
    }

    private static MensagemRecebida Mensagem(string texto) =>
        new() { Telefone = Telefone, Texto = texto, RecebidaEm = CenarioAssistente.SextaAsOito };
}
