using MedFacil.Domain.Pagamentos;

namespace MedFacil.Domain.Tests.Fakes;

public sealed class PagamentoRepositoryFake : IPagamentoRepository
{
    private readonly List<Pagamento> _pagamentos = [];

    public IReadOnlyList<Pagamento> Pagamentos => _pagamentos;

    public Task<bool> ExisteParaConsulta(Guid consultaId) =>
        Task.FromResult(_pagamentos.Exists(pagamento => pagamento.ConsultaId == consultaId));

    public Task Adicionar(Pagamento pagamento)
    {
        _pagamentos.Add(pagamento);
        return Task.CompletedTask;
    }
}
