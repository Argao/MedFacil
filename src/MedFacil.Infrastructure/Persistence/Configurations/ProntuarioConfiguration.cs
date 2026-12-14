using MedFacil.Domain.Consultas;
using MedFacil.Domain.Pacientes;
using MedFacil.Domain.Prontuarios;
using MedFacil.Domain.Prontuarios.Situacoes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MedFacil.Infrastructure.Persistence.Configurations;

public sealed class ProntuarioConfiguration : IEntityTypeConfiguration<Prontuario>
{
    private const int TamanhoTexto = 4000;

    public void Configure(EntityTypeBuilder<Prontuario> builder)
    {
        builder.ToTable("Prontuarios");
        builder.HasKey(prontuario => prontuario.Id);
        builder.Property(prontuario => prontuario.Id).ValueGeneratedNever();
        builder.HasOne<Paciente>().WithMany().HasForeignKey(prontuario => prontuario.PacienteId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(prontuario => prontuario.PacienteId).IsUnique();
        builder.Property(prontuario => prontuario.UltimoRegistroEm).IsRequired();
        builder.Ignore(prontuario => prontuario.Eventos);
        builder.OwnsOne(prontuario => prontuario.Antecedentes, ConfigurarAntecedentes);
        builder.Navigation(prontuario => prontuario.Antecedentes).IsRequired();
        builder.OwnsMany(prontuario => prontuario.Atendimentos, ConfigurarAtendimentos);
        builder.Navigation(prontuario => prontuario.Atendimentos).HasField("_atendimentos").UsePropertyAccessMode(PropertyAccessMode.Field);
    }

    private static void ConfigurarAntecedentes(OwnedNavigationBuilder<Prontuario, Antecedentes> antecedentes)
    {
        antecedentes.Property(item => item.Alergias).HasColumnName("Alergias").HasMaxLength(TamanhoTexto).IsRequired();
        antecedentes.Property(item => item.Doencas).HasColumnName("Doencas").HasMaxLength(TamanhoTexto).IsRequired();
        antecedentes.Property(item => item.Medicamentos).HasColumnName("Medicamentos").HasMaxLength(TamanhoTexto).IsRequired();
    }

    private static void ConfigurarAtendimentos(OwnedNavigationBuilder<Prontuario, Atendimento> atendimentos)
    {
        atendimentos.ToTable("Atendimentos");
        atendimentos.WithOwner().HasForeignKey("ProntuarioId");
        atendimentos.HasKey(atendimento => atendimento.Id);
        atendimentos.Property(atendimento => atendimento.Id).ValueGeneratedNever();
        atendimentos.HasOne<Consulta>().WithMany().HasForeignKey(atendimento => atendimento.ConsultaId).OnDelete(DeleteBehavior.Restrict);
        atendimentos.HasIndex(atendimento => atendimento.ConsultaId).IsUnique();
        atendimentos.Property(atendimento => atendimento.Situacao)
            .HasConversion(situacao => situacao.Nome, nome => SituacoesAtendimento.DoNome(nome))
            .HasMaxLength(20)
            .IsRequired();
        atendimentos.OwnsOne(atendimento => atendimento.Dados, ConfigurarDados);
        atendimentos.Navigation(atendimento => atendimento.Dados).IsRequired();
        atendimentos.OwnsMany(atendimento => atendimento.Adendos, ConfigurarAdendos);
        atendimentos.Navigation(atendimento => atendimento.Adendos).HasField("_adendos").UsePropertyAccessMode(PropertyAccessMode.Field);
    }

    private static void ConfigurarDados(OwnedNavigationBuilder<Atendimento, DadosClinicos> dados)
    {
        dados.Property(item => item.Queixa).HasColumnName("Queixa").HasMaxLength(TamanhoTexto).IsRequired();
        dados.Property(item => item.Exame).HasColumnName("Exame").HasMaxLength(TamanhoTexto).IsRequired();
        dados.Property(item => item.HipoteseDiagnostica).HasColumnName("HipoteseDiagnostica").HasMaxLength(TamanhoTexto).IsRequired();
        dados.Property(item => item.Conduta).HasColumnName("Conduta").HasMaxLength(TamanhoTexto).IsRequired();
    }

    private static void ConfigurarAdendos(OwnedNavigationBuilder<Atendimento, Adendo> adendos)
    {
        adendos.ToTable("Adendos");
        adendos.WithOwner().HasForeignKey("AtendimentoId");
        adendos.Property<int>("Id");
        adendos.HasKey("Id");
        adendos.Property(adendo => adendo.Texto).HasMaxLength(TamanhoTexto).IsRequired();
    }
}
