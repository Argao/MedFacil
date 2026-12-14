using MedFacil.Domain.Convenios;
using MedFacil.Infrastructure.Persistence.Conversores;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MedFacil.Infrastructure.Persistence.Configurations;

public sealed class ConvenioConfiguration : IEntityTypeConfiguration<Convenio>
{
    public void Configure(EntityTypeBuilder<Convenio> builder)
    {
        builder.ToTable("Convenios");
        builder.HasKey(convenio => convenio.Id);
        builder.Property(convenio => convenio.Id).ValueGeneratedNever();
        builder.Property(convenio => convenio.Nome).HasMaxLength(150).IsRequired();
        builder.Property(convenio => convenio.ValorConsulta).HasConversion<DinheiroConverter>().IsRequired();
        builder.Property(convenio => convenio.Ativo).IsRequired();
        builder.HasData(DadosIniciais.Convenios());
    }
}
