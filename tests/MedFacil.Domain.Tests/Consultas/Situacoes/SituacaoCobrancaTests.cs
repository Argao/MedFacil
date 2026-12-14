using MedFacil.Domain.Cobrancas;
using MedFacil.Domain.Consultas.Situacoes;

namespace MedFacil.Domain.Tests.Consultas.Situacoes;

public class SituacaoCobrancaTests
{
    public static TheoryData<SituacaoConsultaState> SituacoesQueNaoPodemSerCobradas =>
    [
        SituacoesConsulta.Agendada,
        SituacoesConsulta.Confirmada,
        SituacoesConsulta.Cancelada,
        SituacoesConsulta.Falta,
    ];

    [Theory]
    [MemberData(nameof(SituacoesQueNaoPodemSerCobradas))]
    public void CA08_SituacaoNaoRealizadaNaoPodeSerCobrada(SituacaoConsultaState situacao) =>
        Assert.Throws<CobrancaNaoPermitidaException>(situacao.GarantirQuePodeSerCobrada);

    [Fact]
    public void RN17_RealizadaPodeSerCobrada() => SituacoesConsulta.Realizada.GarantirQuePodeSerCobrada();
}
