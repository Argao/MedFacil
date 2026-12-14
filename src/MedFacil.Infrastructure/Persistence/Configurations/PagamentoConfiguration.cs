using MedFacil.Domain.Consultas;
using MedFacil.Domain.Pagamentos;
using MedFacil.Infrastructure.Persistence.Conversores;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MedFacil.Infrastructure.Persistence.Configurations;

public sealed class PagamentoConfiguration : IEntityTypeConfiguration<Pagamento>
{
    public void Configure(EntityTypeBuilder<Pagamento> builder)
    {
        builder.ToTable("Pagamentos");
        builder.HasKey(pagamento => pagamento.Id);
        builder.Property(pagamento => pagamento.Id).ValueGeneratedNever();
        builder.Property(pagamento => pagamento.Valor).HasConversion<DinheiroConverter>().IsRequired();
        builder.Property(pagamento => pagamento.Forma).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(pagamento => pagamento.Situacao).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(pagamento => pagamento.RegistradoEm).IsRequired();
        builder.HasOne<Consulta>().WithMany().HasForeignKey(pagamento => pagamento.ConsultaId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(pagamento => pagamento.ConsultaId).IsUnique();
    }
}
