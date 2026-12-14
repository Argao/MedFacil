using MedFacil.Domain.Consultas;
using MedFacil.Domain.Consultas.Situacoes;
using MedFacil.Domain.Medicos;
using MedFacil.Domain.Pacientes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MedFacil.Infrastructure.Persistence.Configurations;

public sealed class ConsultaConfiguration : IEntityTypeConfiguration<Consulta>
{
    public void Configure(EntityTypeBuilder<Consulta> builder)
    {
        builder.ToTable("Consultas");
        builder.HasKey(consulta => consulta.Id);
        builder.Property(consulta => consulta.Id).ValueGeneratedNever();
        builder.OwnsOne(consulta => consulta.Periodo, ConfigurarPeriodo);
        builder.Ignore(consulta => consulta.Eventos);
        builder.Property(consulta => consulta.Tipo).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(consulta => consulta.Situacao)
            .HasConversion(situacao => situacao.Nome, nome => SituacoesConsulta.DoNome(nome))
            .HasMaxLength(20)
            .IsRequired();
        builder.HasOne<Paciente>().WithMany().HasForeignKey(consulta => consulta.PacienteId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Medico>().WithMany().HasForeignKey(consulta => consulta.MedicoId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Consulta>().WithMany().HasForeignKey(consulta => consulta.ConsultaOrigemId).OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigurarPeriodo(OwnedNavigationBuilder<Consulta, PeriodoConsulta> periodo)
    {
        periodo.Property(item => item.Inicio).HasColumnName("Inicio").IsRequired();
        periodo.Property(item => item.Fim).HasColumnName("Fim").IsRequired();
        periodo.HasIndex(item => item.Inicio);
    }
}
