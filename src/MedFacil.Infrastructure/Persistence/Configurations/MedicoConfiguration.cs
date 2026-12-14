using MedFacil.Domain.Medicos;
using MedFacil.Infrastructure.Persistence.Conversores;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MedFacil.Infrastructure.Persistence.Configurations;

public sealed class MedicoConfiguration : IEntityTypeConfiguration<Medico>
{
    public void Configure(EntityTypeBuilder<Medico> builder)
    {
        builder.ToTable("Medicos");
        builder.HasKey(medico => medico.Id);
        builder.Property(medico => medico.Id).ValueGeneratedNever();
        builder.Property(medico => medico.Nome).HasMaxLength(150).IsRequired();
        builder.Property(medico => medico.Especialidade).HasMaxLength(100).IsRequired();
        builder.Property(medico => medico.DuracaoConsulta).IsRequired();
        builder.Property(medico => medico.ValorConsulta).HasConversion<DinheiroConverter>().IsRequired();
        builder.OwnsMany(medico => medico.HorariosAtendimento, ConfigurarHorarios);
        builder.Navigation(medico => medico.HorariosAtendimento)
            .HasField("_horariosAtendimento")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.HasData(DadosIniciais.Medicos());
    }

    private static void ConfigurarHorarios(OwnedNavigationBuilder<Medico, HorarioAtendimento> horario)
    {
        horario.ToTable("HorariosAtendimento");
        horario.WithOwner().HasForeignKey("MedicoId");
        horario.Property<int>("Id");
        horario.HasKey("Id");
        horario.Property(item => item.DiaSemana).IsRequired();
        horario.OwnsOne(item => item.Faixa, ConfigurarFaixa);
        horario.HasData(DadosIniciais.HorariosAtendimento());
    }

    private static void ConfigurarFaixa(OwnedNavigationBuilder<HorarioAtendimento, FaixaHorario> faixa)
    {
        faixa.Property(item => item.Inicio).HasColumnName("HoraInicio").IsRequired();
        faixa.Property(item => item.Fim).HasColumnName("HoraFim").IsRequired();
        faixa.HasData(DadosIniciais.FaixasDosHorarios());
    }
}
