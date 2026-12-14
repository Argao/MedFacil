using MedFacil.Domain.Assistente;
using MedFacil.Domain.Common.Eventos;
using MedFacil.Domain.Consultas;
using MedFacil.Domain.Convenios;
using MedFacil.Domain.Lembretes;
using MedFacil.Domain.Medicos;
using MedFacil.Domain.Pacientes;
using MedFacil.Domain.Pagamentos;
using MedFacil.Domain.Prontuarios;
using MedFacil.Domain.Prontuarios.Auditoria;
using MedFacil.Domain.Usuarios;
using Microsoft.EntityFrameworkCore;

namespace MedFacil.Infrastructure.Persistence;

public sealed class MedFacilDbContext(DbContextOptions<MedFacilDbContext> options, IDomainEventDispatcher despachante)
    : DbContext(options)
{
    public DbSet<Consulta> Consultas => Set<Consulta>();

    public DbSet<Medico> Medicos => Set<Medico>();

    public DbSet<Paciente> Pacientes => Set<Paciente>();

    public DbSet<Convenio> Convenios => Set<Convenio>();

    public DbSet<Pagamento> Pagamentos => Set<Pagamento>();

    public DbSet<Lembrete> Lembretes => Set<Lembrete>();

    public DbSet<ConversaAgendamento> Conversas => Set<ConversaAgendamento>();

    public DbSet<Usuario> Usuarios => Set<Usuario>();

    public DbSet<Prontuario> Prontuarios => Set<Prontuario>();

    public DbSet<RegistroAcessoProntuario> RegistrosAcessoProntuario => Set<RegistroAcessoProntuario>();

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var alteracoes = await base.SaveChangesAsync(cancellationToken);
        await despachante.Despachar(RetirarEventos());
        return alteracoes;
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(MedFacilDbContext).Assembly);

    private List<IDomainEvent> RetirarEventos() =>
        ChangeTracker.Entries<AgregadoRaizSubject>().SelectMany(entrada => entrada.Entity.RetirarEventos()).ToList();
}
