using MedFacil.Domain.Consultas;
using MedFacil.Domain.Consultas.Situacoes;

namespace MedFacil.Domain.Tests.Consultas.Situacoes;

public class SituacoesFinaisTests
{
    private static readonly Dictionary<string, Func<SituacaoConsultaState, SituacaoConsultaState>> Acoes = new()
    {
        ["Confirmar"] = situacao => situacao.Confirmar(),
        ["Realizar"] = situacao => situacao.Realizar(),
        ["Remarcar"] = situacao => situacao.Remarcar(),
        ["Cancelar"] = situacao => situacao.Cancelar(),
        ["RegistrarFalta"] = situacao => situacao.RegistrarFalta(),
    };

    public static TheoryData<string, string> SituacoesFinaisEAcoes()
    {
        var dados = new TheoryData<string, string>();
        foreach (var situacao in new[] { "Realizada", "Cancelada", "Falta" })
            Acoes.Keys.ToList().ForEach(acao => dados.Add(situacao, acao));

        return dados;
    }

    [Theory]
    [MemberData(nameof(SituacoesFinaisEAcoes))]
    public void CA12_SituacoesFinaisRecusamQualquerAcao(string nomeSituacao, string acao)
    {
        var situacao = SituacoesConsulta.DoNome(nomeSituacao);

        Assert.Throws<TransicaoSituacaoInvalidaException>(() => Acoes[acao](situacao));
    }

    [Fact]
    public void RN16_RealizadaPodeOriginarRetorno()
    {
        SituacoesConsulta.Realizada.GarantirQuePodeOriginarRetorno();
    }

    [Theory]
    [InlineData("Cancelada")]
    [InlineData("Falta")]
    public void RN16_CanceladaEFaltaNaoPodemOriginarRetorno(string nomeSituacao)
    {
        var situacao = SituacoesConsulta.DoNome(nomeSituacao);

        Assert.Throws<RetornoInvalidoException>(() => situacao.GarantirQuePodeOriginarRetorno());
    }
}
