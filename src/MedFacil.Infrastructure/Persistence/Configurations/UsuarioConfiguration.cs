using MedFacil.Domain.Medicos;
using MedFacil.Domain.Usuarios;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MedFacil.Infrastructure.Persistence.Configurations;

public sealed class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.ToTable("Usuarios");
        builder.HasKey(usuario => usuario.Id);
        builder.Property(usuario => usuario.Id).ValueGeneratedNever();
        builder.Property(usuario => usuario.Login).HasMaxLength(60).IsRequired();
        builder.HasIndex(usuario => usuario.Login).IsUnique();
        builder.Property(usuario => usuario.SenhaHash).HasMaxLength(200).IsRequired();
        builder.Property(usuario => usuario.Perfil).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.HasOne<Medico>().WithMany().HasForeignKey(usuario => usuario.MedicoId).OnDelete(DeleteBehavior.Restrict);
        builder.HasData(DadosIniciais.Usuarios());
    }
}
