using MedFacil.Application.Acesso;
using MedFacil.Application.Agendamento;
using MedFacil.Application.Medicos;
using MedFacil.Application.Pacientes;
using MedFacil.Application.Assistente;
using MedFacil.Application.Lembretes;
using MedFacil.Application.Prontuarios;
using MedFacil.Domain.Consultas;
using MedFacil.Domain.Convenios;
using MedFacil.Domain.Lembretes;
using MedFacil.Domain.Medicos;
using MedFacil.Domain.Notificacoes;
using MedFacil.Domain.Pacientes;
using MedFacil.Domain.Pagamentos;
using MedFacil.Domain.Prontuarios;
using MedFacil.Domain.Prontuarios.Auditoria;
using MedFacil.Domain.Usuarios;
using MedFacil.Infrastructure.Acesso;
using MedFacil.Domain.Assistente;
using MedFacil.Domain.Common.Eventos;
using MedFacil.Infrastructure.Notificacoes.Email;
using MedFacil.Infrastructure.Notificacoes.Simulacao;
using MedFacil.Infrastructure.Notificacoes.WhatsApp;
using MedFacil.Infrastructure.Persistence;
using MedFacil.Infrastructure.Persistence.Eventos;
using MedFacil.Infrastructure.Queries;
using MedFacil.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace MedFacil.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<MedFacilDbContext>(options => options.UseSqlite(connectionString));
        services.AddScoped<IDomainEventDispatcher, DomainEventDispatcher>();
        services.AddScoped<IConsultaRepository, ConsultaRepository>();
        services.AddScoped<IMedicoRepository, MedicoRepository>();
        services.AddScoped<IPacienteRepository, PacienteRepository>();
        services.AddScoped<IConvenioRepository, ConvenioRepository>();
        services.AddScoped<IPagamentoRepository, PagamentoRepository>();
        services.AddScoped<ILembreteRepository, LembreteRepository>();
        services.AddScoped<IAgendaQuery, AgendaQuery>();
        services.AddScoped<IMensagemLembreteQuery, MensagemLembreteQuery>();
        services.AddScoped<IConversaAgendamentoRepository, ConversaAgendamentoRepository>();
        services.AddScoped<IConsultaAlvoQuery, ConsultaAlvoQuery>();
        services.AddScoped<IHistoricoFaltasQuery, HistoricoFaltasQuery>();
        services.AddScoped<IConversaQuery, ConversaQuery>();
        services.AddScoped<IUsuarioRepository, UsuarioRepository>();
        services.AddScoped<IPacienteQuery, PacienteQuery>();
        services.AddScoped<IMedicoQuery, MedicoQuery>();
        services.AddProntuario();
        services.AddSingleton<ISenhaHasher, SenhaHasher>();
        services.AddSingleton<IGeradorToken, GeradorTokenJwt>();
        return services.AddNotificacoes();
    }

    private static void AddProntuario(this IServiceCollection services)
    {
        services.AddScoped<IRegistroAcessoRepository, RegistroAcessoRepository>();
        services.AddScoped<IRegistroAcessoQuery, RegistroAcessoQuery>();
        services.AddScoped<ProntuarioRepository>();
        services.AddScoped<IProntuarioRepository>(provider => new ProntuarioRepositoryAuditadoConcreteDecorator(
            provider.GetRequiredService<ProntuarioRepository>(),
            provider.GetRequiredService<IAuditoriaProntuario>()));
    }

    private static IServiceCollection AddNotificacoes(this IServiceCollection services)
    {
        services.AddSingleton<CaixaSaidaSimulada>();
        services.AddScoped<IWhatsAppGatewayAdaptee, WhatsAppGatewaySimulado>();
        services.AddScoped<IEmailGatewayAdaptee, EmailGatewaySimulado>();
        services.AddScoped<ICanalNotificacaoAdapter, WhatsAppCanalConcreteAdapter>();
        services.AddScoped<ICanalNotificacaoAdapter, EmailCanalConcreteAdapter>();
        return services;
    }

    public static void ApplyMigrations(this IServiceProvider services)
    {
        using var scope = services.CreateScope();
        scope.ServiceProvider.GetRequiredService<MedFacilDbContext>().Database.Migrate();
    }
}
