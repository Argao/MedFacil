using MedFacil.Domain.Assistente;
using MedFacil.Domain.Assistente.IA;
using MedFacil.Domain.Assistente.Tratamentos;

using MedFacil.Domain.Tests.Fakes;

namespace MedFacil.Domain.Tests.Assistente.Tratamentos;

public class TratamentoIntencaoResolverTests
{
    [Theory]
    [InlineData(IntencaoPaciente.Confirmar, typeof(TratarConfirmacaoConcreteStrategy))]
    [InlineData(IntencaoPaciente.Cancelar, typeof(TratarCancelamentoConcreteStrategy))]
    [InlineData(IntencaoPaciente.Remarcar, typeof(TratarRemarcacaoConcreteStrategy))]
    [InlineData(IntencaoPaciente.EscolherHorario, typeof(TratarEscolhaHorarioConcreteStrategy))]
    [InlineData(IntencaoPaciente.Outro, typeof(TratarOutroConcreteStrategy))]
    public void DevolveOTratamentoDaIntencao(IntencaoPaciente intencao, Type tratamento) =>
        Assert.IsType(tratamento, new CenarioAssistente().Tratamentos.Para(intencao));

    [Fact]
    public async Task OutroNaoFoiCompreendido() =>
        await Assert.ThrowsAsync<MensagemNaoCompreendidaException>(() => new TratarOutroConcreteStrategy().Tratar(null!));
}
