using MedFacil.Domain.Cobrancas;
using MedFacil.Domain.Common;
using MedFacil.Domain.Pagamentos;

namespace MedFacil.Domain.Tests.Pagamentos;

public class PagamentoTests
{
    private static readonly DateTime SegundaAsDez = new(2026, 12, 7, 10, 0, 0);

    private static readonly Cobranca Particular = new(Dinheiro.Criar(300m), RegraCobranca.Particular);

    [Fact]
    public void CA09_PagamentoEmPixFicaPagoComOValorDaCobranca()
    {
        var consultaId = Guid.NewGuid();

        var pagamento = Pagamento.Registrar(Particular, Dados(consultaId, FormaPagamento.Pix));

        Assert.Equal(consultaId, pagamento.ConsultaId);
        Assert.Equal(Dinheiro.Criar(300m), pagamento.Valor);
        Assert.Equal(FormaPagamento.Pix, pagamento.Forma);
        Assert.Equal(SituacaoPagamento.Pago, pagamento.Situacao);
        Assert.Equal(SegundaAsDez, pagamento.RegistradoEm);
    }

    [Theory]
    [InlineData(FormaPagamento.Dinheiro)]
    [InlineData(FormaPagamento.Cartao)]
    public void DinheiroECartaoFicamPagos(FormaPagamento forma) =>
        Assert.Equal(SituacaoPagamento.Pago, Pagamento.Registrar(Particular, Dados(Guid.NewGuid(), forma)).Situacao);

    [Fact]
    public void CA10_PagamentoPorConvenioFicaAFaturar()
    {
        var convenio = new Cobranca(Dinheiro.Criar(150m), RegraCobranca.Convenio);

        var pagamento = Pagamento.Registrar(convenio, Dados(Guid.NewGuid(), FormaPagamento.Convenio));

        Assert.Equal(SituacaoPagamento.AFaturar, pagamento.Situacao);
    }

    [Fact]
    public void RN19_CobrancaIsentaNaoGeraPagamento()
    {
        var retornoGratuito = new Cobranca(Dinheiro.Zero, RegraCobranca.RetornoGratuito);

        Assert.Throws<CobrancaIsentaException>(() => Pagamento.Registrar(retornoGratuito, Dados(Guid.NewGuid(), FormaPagamento.Pix)));
    }

    private static DadosPagamento Dados(Guid consultaId, FormaPagamento forma) => new()
    {
        ConsultaId = consultaId,
        Forma = forma,
        RegistradoEm = SegundaAsDez,
    };
}
