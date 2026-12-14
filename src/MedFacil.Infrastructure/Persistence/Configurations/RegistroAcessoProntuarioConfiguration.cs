using MedFacil.Domain.Pacientes;
using MedFacil.Domain.Prontuarios.Auditoria;
using MedFacil.Domain.Usuarios;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MedFacil.Infrastructure.Persistence.Configurations;

public sealed class RegistroAcessoProntuarioConfiguration : IEntityTypeConfiguration<RegistroAcessoProntuario>
{
    public void Configure(EntityTypeBuilder<RegistroAcessoProntuario> builder)
    {
        builder.ToTable("RegistrosAcessoProntuario");
        builder.HasKey(registro => registro.Id);
        builder.Property(registro => registro.Id).ValueGeneratedNever();
        builder.Property(registro => registro.ProntuarioId).IsRequired();
        builder.Property(registro => registro.Tipo).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(registro => registro.Em).IsRequired();
        builder.HasOne<Paciente>().WithMany().HasForeignKey(registro => registro.PacienteId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Usuario>().WithMany().HasForeignKey(registro => registro.UsuarioId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(registro => registro.PacienteId);
    }
}
