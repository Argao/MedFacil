using MedFacil.Domain.Pagamentos;
using MedFacil.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace MedFacil.Infrastructure.Repositories;

public sealed class PagamentoRepository(MedFacilDbContext contexto) : IPagamentoRepository
{
    public Task<bool> ExisteParaConsulta(Guid consultaId) =>
        contexto.Pagamentos.AnyAsync(pagamento => pagamento.ConsultaId == consultaId);

    public async Task Adicionar(Pagamento pagamento)
    {
        contexto.Pagamentos.Add(pagamento);
        await contexto.SaveChangesAsync();
    }
}
