using MedFacil.Domain.Assistente;
using MedFacil.Domain.Assistente.Etapas;

namespace MedFacil.Domain.Tests.Assistente.Etapas;

public class EtapaConversaStateTests
{
    [Fact]
    public void AguardandoRespostaComConfirmacaoOuCancelamentoEncerra() =>
        Assert.Same(EtapasConversa.Encerrada, EtapasConversa.AguardandoResposta.Encerrar());

    [Fact]
    public void AguardandoRespostaComRemarcacaoPassaAAguardarEscolha() =>
        Assert.Same(EtapasConversa.AguardandoEscolha, EtapasConversa.AguardandoResposta.OferecerHorarios());

    [Fact]
    public void AguardandoEscolhaComHorarioEscolhidoEncerra() =>
        Assert.Same(EtapasConversa.Encerrada, EtapasConversa.AguardandoEscolha.Encerrar());

    [Theory]
    [InlineData("AguardandoResposta")]
    [InlineData("AguardandoEscolha")]
    public void EtapaAtivaComPedidoForaDasRegrasEncaminha(string etapa) =>
        Assert.Same(EtapasConversa.Encaminhada, EtapasConversa.DoNome(etapa).Encaminhar());

    [Theory]
    [InlineData("Encerrada")]
    [InlineData("Encaminhada")]
    public void EncerradaEEncaminhadaRecusamTransicoes(string nome)
    {
        var etapa = EtapasConversa.DoNome(nome);

        Assert.Throws<TransicaoEtapaInvalidaException>(etapa.Encerrar);
        Assert.Throws<TransicaoEtapaInvalidaException>(etapa.Encaminhar);
        Assert.Throws<TransicaoEtapaInvalidaException>(etapa.OferecerHorarios);
    }

    [Theory]
    [InlineData("AguardandoResposta")]
    [InlineData("Encerrada")]
    [InlineData("Encaminhada")]
    public void SoAguardandoEscolhaAceitaEscolha(string nome) =>
        Assert.Throws<TransicaoEtapaInvalidaException>(EtapasConversa.DoNome(nome).GarantirQueAguardaEscolha);

    [Fact]
    public void AguardandoEscolhaAceitaEscolha() => EtapasConversa.AguardandoEscolha.GarantirQueAguardaEscolha();

    [Theory]
    [InlineData("AguardandoResposta", true)]
    [InlineData("AguardandoEscolha", true)]
    [InlineData("Encerrada", false)]
    [InlineData("Encaminhada", false)]
    public void AguardaAssistenteSoNasEtapasAtivas(string nome, bool aguarda) =>
        Assert.Equal(aguarda, EtapasConversa.DoNome(nome).AguardaAssistente);

    [Fact]
    public void DoNomeDesconhecidoEhRecusado() => Assert.Throws<ArgumentException>(() => EtapasConversa.DoNome("Pausada"));
}
