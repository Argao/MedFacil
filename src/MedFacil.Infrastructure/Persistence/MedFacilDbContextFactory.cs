using MedFacil.Infrastructure.Persistence.Eventos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace MedFacil.Infrastructure.Persistence;

public sealed class MedFacilDbContextFactory : IDesignTimeDbContextFactory<MedFacilDbContext>
{
    public MedFacilDbContext CreateDbContext(string[] args) =>
        new(new DbContextOptionsBuilder<MedFacilDbContext>().UseSqlite("Data Source=medfacil.db").Options, new DespachanteNulo());
}
