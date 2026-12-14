using MedFacil.Domain.Common.Eventos;
using MedFacil.Infrastructure.Persistence;
using MedFacil.Infrastructure.Persistence.Eventos;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace MedFacil.API.Tests.Persistencia;

public sealed class BancoEmMemoria : IDisposable
{
    private readonly SqliteConnection _conexao = new("Data Source=:memory:");

    public BancoEmMemoria()
    {
        _conexao.Open();
        using var contexto = NovoContexto();
        contexto.Database.Migrate();
    }

    public MedFacilDbContext NovoContexto() => NovoContexto(new DespachanteNulo());

    public MedFacilDbContext NovoContexto(IDomainEventDispatcher despachante) =>
        new(new DbContextOptionsBuilder<MedFacilDbContext>().UseSqlite(_conexao).Options, despachante);

    public void Dispose() => _conexao.Dispose();
}
