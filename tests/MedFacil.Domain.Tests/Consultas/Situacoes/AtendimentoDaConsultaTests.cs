using MedFacil.Domain.Consultas.Situacoes;
using MedFacil.Domain.Prontuarios;

namespace MedFacil.Domain.Tests.Consultas.Situacoes;

public class AtendimentoDaConsultaTests
{
    [Fact]
    public void RN39_ConsultaRealizadaPodeTerAtendimento() => SituacoesConsulta.Realizada.GarantirQuePodeTerAtendimento();

    [Theory]
    [InlineData("Agendada")]
    [InlineData("Confirmada")]
    [InlineData("Cancelada")]
    [InlineData("Falta")]
    public void RN39_SoRealizadaPodeTerAtendimento(string situacao) =>
        Assert.Throws<AtendimentoNaoPermitidoException>(SituacoesConsulta.DoNome(situacao).GarantirQuePodeTerAtendimento);
}
