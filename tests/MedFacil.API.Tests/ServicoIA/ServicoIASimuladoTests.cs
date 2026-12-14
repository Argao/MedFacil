using MedFacil.Domain.Assistente.IA;
using MedFacil.Infrastructure.ServicoIA;

namespace MedFacil.API.Tests.ServicoIA;

public class ServicoIASimuladoTests
{
    [Theory]
    [InlineData("Confirmo", IntencaoPaciente.Confirmar)]
    [InlineData("Sim, estarei lá", IntencaoPaciente.Confirmar)]
    [InlineData("quero cancelar", IntencaoPaciente.Cancelar)]
    [InlineData("posso trocar o horário?", IntencaoPaciente.Remarcar)]
    [InlineData("Preciso remarcar", IntencaoPaciente.Remarcar)]
    [InlineData("talvez", IntencaoPaciente.Outro)]
    public async Task ReconhecePalavrasChave(string mensagem, IntencaoPaciente esperada) =>
        Assert.Equal(esperada, (await Interpretar(mensagem)).Intencao);

    [Fact]
    public async Task NumeroSozinhoEhEscolhaDeHorario() =>
        Assert.Equal(new InterpretacaoMensagem(IntencaoPaciente.EscolherHorario, 2), await Interpretar(" 2 "));

    private static Task<InterpretacaoMensagem> Interpretar(string mensagem) =>
        new ServicoIASimulado().Interpretar(ContextosDeTeste.Com(mensagem));
}
