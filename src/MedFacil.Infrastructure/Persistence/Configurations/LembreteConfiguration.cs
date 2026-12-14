using MedFacil.Domain.Consultas;
using MedFacil.Domain.Lembretes;
using MedFacil.Domain.Lembretes.Situacoes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MedFacil.Infrastructure.Persistence.Configurations;

public sealed class LembreteConfiguration : IEntityTypeConfiguration<Lembrete>
{
    public void Configure(EntityTypeBuilder<Lembrete> builder)
    {
        builder.ToTable("Lembretes");
        builder.HasKey(lembrete => lembrete.Id);
        builder.Property(lembrete => lembrete.Id).ValueGeneratedNever();
        builder.Property(lembrete => lembrete.EnviarEm).IsRequired();
        builder.Property(lembrete => lembrete.Situacao)
            .HasConversion(situacao => situacao.Nome, nome => SituacoesLembrete.DoNome(nome))
            .HasMaxLength(20)
            .IsRequired();
        builder.Property(lembrete => lembrete.EnviadoEm);
        builder.HasOne<Consulta>().WithMany().HasForeignKey(lembrete => lembrete.ConsultaId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(lembrete => new { lembrete.Situacao, lembrete.EnviarEm });
    }
}
