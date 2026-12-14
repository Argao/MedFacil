using MedFacil.Domain.Convenios;
using MedFacil.Domain.Pacientes;
using MedFacil.Infrastructure.Persistence.Conversores;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MedFacil.Infrastructure.Persistence.Configurations;

public sealed class PacienteConfiguration : IEntityTypeConfiguration<Paciente>
{
    public void Configure(EntityTypeBuilder<Paciente> builder)
    {
        builder.ToTable("Pacientes");
        builder.HasKey(paciente => paciente.Id);
        builder.Property(paciente => paciente.Id).ValueGeneratedNever();
        builder.Property(paciente => paciente.Nome).HasMaxLength(150).IsRequired();
        builder.Property(paciente => paciente.Cpf).HasConversion<CpfConverter>().HasMaxLength(11).IsRequired();
        builder.HasIndex(paciente => paciente.Cpf).IsUnique();
        builder.OwnsOne(paciente => paciente.Carteirinha, ConfigurarCarteirinha);
        builder.OwnsOne(paciente => paciente.Contato, ConfigurarContato);
        builder.HasData(DadosIniciais.Pacientes());
    }

    private static void ConfigurarCarteirinha(OwnedNavigationBuilder<Paciente, Carteirinha> carteirinha)
    {
        carteirinha.Property(item => item.ConvenioId).HasColumnName("CarteirinhaConvenioId");
        carteirinha.Property(item => item.Numero).HasColumnName("CarteirinhaNumero").HasMaxLength(40);
        carteirinha.HasOne<Convenio>().WithMany().HasForeignKey(item => item.ConvenioId).OnDelete(DeleteBehavior.Restrict);
        carteirinha.HasData(DadosIniciais.Carteirinhas());
    }

    private static void ConfigurarContato(OwnedNavigationBuilder<Paciente, Contato> contato)
    {
        contato.Property(item => item.Telefone).HasColumnName("ContatoTelefone").HasMaxLength(11);
        contato.Property(item => item.Email).HasColumnName("ContatoEmail").HasMaxLength(254);
        contato.HasData(DadosIniciais.Contatos());
    }
}
