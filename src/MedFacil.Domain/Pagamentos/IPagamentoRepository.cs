namespace MedFacil.Domain.Pagamentos;

public interface IPagamentoRepository
{
    Task<bool> ExisteParaConsulta(Guid consultaId);

    Task Adicionar(Pagamento pagamento);
}
