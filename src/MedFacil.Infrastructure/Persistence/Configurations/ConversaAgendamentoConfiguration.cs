using MedFacil.Domain.Assistente;
using MedFacil.Domain.Assistente.Etapas;
using MedFacil.Domain.Consultas;
using MedFacil.Domain.Pacientes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MedFacil.Infrastructure.Persistence.Configurations;

public sealed class ConversaAgendamentoConfiguration : IEntityTypeConfiguration<ConversaAgendamento>
{
    public void Configure(EntityTypeBuilder<ConversaAgendamento> builder)
    {
        builder.ToTable("ConversasAgendamento");
        builder.HasKey(conversa => conversa.Id);
        builder.Property(conversa => conversa.Id).ValueGeneratedNever();
        builder.Property(conversa => conversa.Telefone).HasMaxLength(11).IsRequired();
        builder.HasIndex(conversa => conversa.Telefone);
        builder.Property(conversa => conversa.Etapa)
            .HasConversion(etapa => etapa.Nome, nome => EtapasConversa.DoNome(nome))
            .HasMaxLength(30)
            .IsRequired();
        builder.Property(conversa => conversa.MotivoEncaminhamento).HasMaxLength(500);
        builder.HasOne<Paciente>().WithMany().HasForeignKey(conversa => conversa.PacienteId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Consulta>().WithMany().HasForeignKey(conversa => conversa.ConsultaId).OnDelete(DeleteBehavior.Restrict);
        builder.Ignore(conversa => conversa.Eventos);
        builder.OwnsOne(conversa => conversa.Resumo, ConfigurarResumo);
        builder.OwnsMany(conversa => conversa.Mensagens, ConfigurarMensagens);
        builder.OwnsMany(conversa => conversa.HorariosOferecidos, ConfigurarHorarios);
        builder.OwnsMany(conversa => conversa.Acoes, ConfigurarAcoes);
        UsarCampos(builder);
    }

    private static void ConfigurarResumo(OwnedNavigationBuilder<ConversaAgendamento, ResumoConsulta> resumo)
    {
        resumo.Property(item => item.PacienteNome).HasColumnName("ResumoPacienteNome").HasMaxLength(150);
        resumo.Property(item => item.MedicoId).HasColumnName("ResumoMedicoId");
        resumo.Property(item => item.MedicoNome).HasColumnName("ResumoMedicoNome").HasMaxLength(150);
        resumo.Property(item => item.InicioConsulta).HasColumnName("ResumoInicioConsulta");
    }

    private static void ConfigurarMensagens(OwnedNavigationBuilder<ConversaAgendamento, MensagemConversa> mensagens)
    {
        mensagens.ToTable("MensagensConversa");
        mensagens.WithOwner().HasForeignKey("ConversaId");
        mensagens.Property<int>("Id");
        mensagens.HasKey("Id");
        mensagens.Property(mensagem => mensagem.Autor).HasConversion<string>().HasMaxLength(20);
        mensagens.Property(mensagem => mensagem.Texto).HasMaxLength(2000);
    }

    private static void ConfigurarHorarios(OwnedNavigationBuilder<ConversaAgendamento, HorarioOferecido> horarios)
    {
        horarios.ToTable("HorariosOferecidos");
        horarios.WithOwner().HasForeignKey("ConversaId");
        horarios.Property<int>("Id");
        horarios.HasKey("Id");
    }

    private static void ConfigurarAcoes(OwnedNavigationBuilder<ConversaAgendamento, AcaoAssistente> acoes)
    {
        acoes.ToTable("AcoesAssistente");
        acoes.WithOwner().HasForeignKey("ConversaId");
        acoes.HasKey(acao => acao.Id);
        acoes.Property(acao => acao.Id).ValueGeneratedNever();
        acoes.Property(acao => acao.Tipo).HasConversion<string>().HasMaxLength(30);
    }

    private static void UsarCampos(EntityTypeBuilder<ConversaAgendamento> builder)
    {
        builder.Navigation(conversa => conversa.Mensagens).HasField("_mensagens").UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Navigation(conversa => conversa.HorariosOferecidos).HasField("_horariosOferecidos").UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Navigation(conversa => conversa.Acoes).HasField("_acoes").UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
