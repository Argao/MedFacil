using MedFacil.Domain.Cobrancas;
using MedFacil.Domain.Common;

namespace MedFacil.Domain.Pagamentos;

public sealed class Pagamento
{
    private static readonly IReadOnlyDictionary<FormaPagamento, SituacaoPagamento> SituacaoInicialPorForma =
        new Dictionary<FormaPagamento, SituacaoPagamento>
        {
            [FormaPagamento.Dinheiro] = SituacaoPagamento.Pago,
            [FormaPagamento.Cartao] = SituacaoPagamento.Pago,
            [FormaPagamento.Pix] = SituacaoPagamento.Pago,
            [FormaPagamento.Convenio] = SituacaoPagamento.AFaturar,
        };

    public Guid Id { get; private set; }

    public Guid ConsultaId { get; private set; }

    public Dinheiro Valor { get; private set; } = Dinheiro.Zero;

    public FormaPagamento Forma { get; private set; }

    public SituacaoPagamento Situacao { get; private set; }

    public DateTime RegistradoEm { get; private set; }

    private Pagamento()
    {
    }

    public static Pagamento Registrar(Cobranca cobranca, DadosPagamento dados)
    {
        if (cobranca.EhIsenta)
            throw new CobrancaIsentaException();

        return new Pagamento
        {
            Id = Guid.NewGuid(),
            ConsultaId = dados.ConsultaId,
            Valor = cobranca.Valor,
            Forma = dados.Forma,
            Situacao = SituacaoInicialPorForma[dados.Forma],
            RegistradoEm = dados.RegistradoEm,
        };
    }
}
