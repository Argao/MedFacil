using MedFacil.Domain.Assistente.IA;
using MedFacil.Infrastructure.ServicoIA;

namespace MedFacil.API.Tests.ServicoIA;

public class RespostaInterpretacaoTests
{
    [Fact]
    public void JsonValidoViraInterpretacao() =>
        Assert.Equal(
            new InterpretacaoMensagem(IntencaoPaciente.EscolherHorario, 3),
            RespostaInterpretacao.Converter("""{"intencao":"EscolherHorario","horarioEscolhido":3}"""));

    [Fact]
    public void IntencaoDesconhecidaViraOutro() =>
        Assert.Equal(
            new InterpretacaoMensagem(IntencaoPaciente.Outro, null),
            RespostaInterpretacao.Converter("""{"intencao":"Elogiar","horarioEscolhido":null}"""));

    [Theory]
    [InlineData("não é json")]
    [InlineData("null")]
    public void JsonInvalidoLancaServicoIndisponivel(string texto) =>
        Assert.Throws<ServicoIAIndisponivelException>(() => RespostaInterpretacao.Converter(texto));
}
