using MedFacil.Domain.Assistente;
using MedFacil.Domain.Assistente.Etapas;
using MedFacil.Domain.Assistente.Eventos;
using MedFacil.Domain.Assistente.IA;
using MedFacil.Domain.Tests.Fakes;

namespace MedFacil.Domain.Tests.Assistente;

public class ConversaAgendamentoTests
{
    private static readonly DateTime SextaAsOito = ConversaDeTeste.SextaAsOito;

    private static readonly DateTime SegundaAsNove = ConversaDeTeste.SegundaAsNove;

    [Fact]
    public void CA08_SemPacienteAbreEncaminhada()
    {
        var conversa = ConversaAgendamento.Abrir(new DadosAberturaConversa { Telefone = "11900000000", AbertaEm = SextaAsOito });

        Assert.Same(EtapasConversa.Encaminhada, conversa.Etapa);
        Assert.False(string.IsNullOrWhiteSpace(conversa.MotivoEncaminhamento));
        Assert.Equal(TipoAcao.Encaminhamento, Assert.Single(conversa.Acoes).Tipo);
    }

    [Fact]
    public void PacienteSemConsultaAbreEncaminhada()
    {
        var semConsulta = new DadosAberturaConversa { Telefone = "11987654321", AbertaEm = SextaAsOito, PacienteId = Guid.NewGuid() };

        Assert.Same(EtapasConversa.Encaminhada, ConversaAgendamento.Abrir(semConsulta).Etapa);
    }

    [Fact]
    public void ComPacienteEConsultaAbreAguardandoResposta()
    {
        var consultaId = Guid.NewGuid();

        var conversa = ConversaDeTeste.AguardandoResposta(consultaId, SegundaAsNove);

        Assert.Same(EtapasConversa.AguardandoResposta, conversa.Etapa);
        Assert.Equal(consultaId, conversa.ConsultaId);
        Assert.Equal(ConversaDeTeste.Telefone, conversa.Telefone);
        Assert.True(conversa.AguardaAssistente);
        Assert.Empty(conversa.Acoes);
    }

    [Fact]
    public void CA17_AberturaGuardaSinalDeHistoricoDeFaltas()
    {
        var dados = ConversaDeTeste.Abertura(Guid.NewGuid(), SegundaAsNove) with { PacienteComHistoricoDeFaltas = true };

        Assert.True(ConversaAgendamento.Abrir(dados).PacienteComHistoricoDeFaltas);
    }

    [Fact]
    public void CA10_MensagemEmConversaEncaminhadaEhRegistrada()
    {
        var conversa = ConversaDeTeste.AguardandoResposta();
        conversa.Encaminhar("Mensagem não compreendida.", SextaAsOito);

        conversa.ReceberMensagem("Alô?", SextaAsOito.AddMinutes(5));

        var mensagem = Assert.Single(conversa.Mensagens);
        Assert.Equal((AutorMensagem.Paciente, "Alô?"), (mensagem.Autor, mensagem.Texto));
        Assert.False(conversa.AguardaAssistente);
    }

    [Fact]
    public void CA03_RN26_MenosDeVinteEQuatroHorasEhRecusado()
    {
        var conversa = ConversaDeTeste.AguardandoResposta(Guid.NewGuid(), SextaAsOito.AddHours(10));

        Assert.Throws<ForaDoPrazoDaAssistenteException>(() => conversa.GarantirAntecedenciaParaAlterar(SextaAsOito));
    }

    [Fact]
    public void RN26_VinteEQuatroHorasOuMaisEhPermitido() =>
        ConversaDeTeste.AguardandoResposta(Guid.NewGuid(), SextaAsOito.AddHours(24)).GarantirAntecedenciaParaAlterar(SextaAsOito);

    [Fact]
    public void CA05_HorarioEscolhidoDevolveOSegundoOfertado()
    {
        var conversa = ComHorariosOferecidos();

        Assert.Equal(SegundaAsNove.AddHours(1), conversa.HorarioEscolhido(2));
        Assert.Same(EtapasConversa.AguardandoEscolha, conversa.Etapa);
        Assert.Equal(TipoAcao.OfertaHorarios, Assert.Single(conversa.Acoes).Tipo);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(4)]
    [InlineData(null)]
    public void EscolhaForaDaListaEhRecusada(int? numero) =>
        Assert.Throws<EscolhaInvalidaException>(() => ComHorariosOferecidos().HorarioEscolhido(numero));

    [Fact]
    public void EscolhaSemHorariosOferecidosEhRecusada() =>
        Assert.Throws<TransicaoEtapaInvalidaException>(() => ConversaDeTeste.AguardandoResposta().HorarioEscolhido(1));

    [Fact]
    public void ResponderRegistraMensagemEEventoAssistenteRespondeu()
    {
        var conversa = ConversaDeTeste.AguardandoResposta();

        conversa.Responder("Consulta confirmada!", SextaAsOito);

        Assert.Equal(AutorMensagem.Assistente, Assert.Single(conversa.Mensagens).Autor);
        Assert.Equal(new AssistenteRespondeu(ConversaDeTeste.Telefone, "Consulta confirmada!"), Assert.Single(conversa.Eventos));
    }

    [Fact]
    public void EncaminharGuardaMotivoERegistraAcao()
    {
        var conversa = ConversaDeTeste.AguardandoResposta();

        conversa.Encaminhar("Pedido fora do prazo.", SextaAsOito);

        Assert.Same(EtapasConversa.Encaminhada, conversa.Etapa);
        Assert.Equal("Pedido fora do prazo.", conversa.MotivoEncaminhamento);
        Assert.Equal(TipoAcao.Encaminhamento, Assert.Single(conversa.Acoes).Tipo);
    }

    [Fact]
    public void ContextoTemOsDadosDaConsultaEOsHorariosOferecidos()
    {
        var conversa = ComHorariosOferecidos();

        var contexto = conversa.ContextoPara("Quero o 2");

        Assert.Equal("Carla Mendes", contexto.PacienteNome);
        Assert.Equal("Dra. Ana Souza", contexto.MedicoNome);
        Assert.Equal(SegundaAsNove, contexto.DataHoraConsulta);
        Assert.Equal("Quero o 2", contexto.Mensagem);
        Assert.Equal(3, contexto.HorariosOferecidos.Count);
    }

    [Fact]
    public void CA11_RN13_ContextoTemSoOsDadosPermitidos()
    {
        var propriedades = typeof(ContextoInterpretacao).GetProperties().Select(propriedade => propriedade.Name).Order();

        Assert.Equal(["DataHoraConsulta", "HorariosOferecidos", "MedicoNome", "Mensagem", "PacienteNome"], propriedades);
    }

    private static ConversaAgendamento ComHorariosOferecidos()
    {
        var conversa = ConversaDeTeste.AguardandoResposta();
        conversa.OferecerHorarios([SegundaAsNove.AddMinutes(30), SegundaAsNove.AddHours(1), SegundaAsNove.AddHours(2)], SextaAsOito);
        return conversa;
    }
}
