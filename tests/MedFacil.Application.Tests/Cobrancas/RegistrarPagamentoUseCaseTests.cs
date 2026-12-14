using MedFacil.Application.Cobrancas;
using MedFacil.Domain.Pagamentos;

namespace MedFacil.Application.Tests.Cobrancas;

public class RegistrarPagamentoUseCaseTests
{
    private readonly CenarioCobranca _cenario = new();

    [Fact]
    public async Task CA09_PixSalvaPagamentoPagoComValorDeTabela()
    {
        var consulta = _cenario.ConsultaRealizadaDe(_cenario.PacienteSemConvenio);

        var pagamento = await Registrar(new RegistrarPagamentoInput(consulta.Id, FormaPagamento.Pix));

        Assert.Equal(300m, pagamento.Valor);
        Assert.Equal(SituacaoPagamento.Pago, pagamento.Situacao);
        Assert.Single(_cenario.Pagamentos.Pagamentos);
    }

    [Fact]
    public async Task CA10_ConvenioSalvaPagamentoAFaturarComValorDoConvenio()
    {
        var consulta = _cenario.ConsultaRealizadaDe(_cenario.PacienteComConvenio);

        var pagamento = await Registrar(new RegistrarPagamentoInput(consulta.Id, FormaPagamento.Convenio));

        Assert.Equal(150m, pagamento.Valor);
        Assert.Equal(SituacaoPagamento.AFaturar, pagamento.Situacao);
    }

    [Fact]
    public async Task CA11_SegundoPagamentoNaoSalva()
    {
        var consulta = _cenario.ConsultaRealizadaDe(_cenario.PacienteSemConvenio);
        await Registrar(new RegistrarPagamentoInput(consulta.Id, FormaPagamento.Pix));

        await Assert.ThrowsAsync<PagamentoJaRegistradoException>(() =>
            Registrar(new RegistrarPagamentoInput(consulta.Id, FormaPagamento.Dinheiro)));
        Assert.Single(_cenario.Pagamentos.Pagamentos);
    }

    [Fact]
    public async Task CA12_RetornoGratuitoNaoSalva()
    {
        var retorno = _cenario.RetornoGratuitoDe(_cenario.PacienteSemConvenio);

        await Assert.ThrowsAsync<CobrancaIsentaException>(() =>
            Registrar(new RegistrarPagamentoInput(retorno.Id, FormaPagamento.Pix)));
        Assert.Empty(_cenario.Pagamentos.Pagamentos);
    }

    private Task<PagamentoOutput> Registrar(RegistrarPagamentoInput input) =>
        new RegistrarPagamentoUseCase(_cenario.Cobranca, _cenario.RegistroPagamento).Executar(input);
}
