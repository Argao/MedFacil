using MedFacil.Domain.Cobrancas;
using MedFacil.Domain.Common;
using MedFacil.Domain.Pagamentos;
using MedFacil.Domain.Pagamentos.Services;
using MedFacil.Domain.Tests.Fakes;

namespace MedFacil.Domain.Tests.Pagamentos.Services;

public class RegistroPagamentoServiceTests
{
    private static readonly Cobranca Particular = new(Dinheiro.Criar(300m), RegraCobranca.Particular);

    private readonly PagamentoRepositoryFake _pagamentos = new();

    [Fact]
    public async Task RegistraEAdicionaComADataDoRelogio()
    {
        var consultaId = Guid.NewGuid();

        var pagamento = await Servico().Registrar(Particular, new PedidoPagamento(consultaId, FormaPagamento.Pix));

        Assert.Same(pagamento, Assert.Single(_pagamentos.Pagamentos));
        Assert.Equal(RelogioDeTeste.SextaAsOito, pagamento.RegistradoEm);
    }

    [Fact]
    public async Task CA11_SegundoPagamentoEhRecusado()
    {
        var pedido = new PedidoPagamento(Guid.NewGuid(), FormaPagamento.Pix);
        await Servico().Registrar(Particular, pedido);

        await Assert.ThrowsAsync<PagamentoJaRegistradoException>(() => Servico().Registrar(Particular, pedido));
        Assert.Single(_pagamentos.Pagamentos);
    }

    private RegistroPagamentoService Servico() => new(_pagamentos, RelogioDeTeste.NaSextaAsOito());
}
