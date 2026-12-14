using MedFacil.Application.Acesso;
using MedFacil.Application.Agendamento;
using MedFacil.Application.Assistente;
using MedFacil.Application.Convenios;
using MedFacil.Application.Medicos;
using MedFacil.Application.Pacientes;
using MedFacil.Application.Cobrancas;
using MedFacil.Application.Lembretes;
using MedFacil.Application.Prontuarios;
using MedFacil.Domain.Assistente.Comandos;
using MedFacil.Domain.Assistente.Eventos;
using MedFacil.Domain.Assistente.Observers;
using MedFacil.Domain.Assistente.Services;
using MedFacil.Domain.Assistente.Tratamentos;
using MedFacil.Domain.Cobrancas.Estrategias;
using MedFacil.Domain.Cobrancas.Services;
using MedFacil.Domain.Common.Eventos;
using MedFacil.Domain.Consultas.Factories;
using MedFacil.Domain.Consultas.Eventos;
using MedFacil.Domain.Consultas.Services;
using MedFacil.Domain.Lembretes.Observers;
using MedFacil.Domain.Notificacoes.Services;
using MedFacil.Domain.Pacientes.Services;
using MedFacil.Domain.Pagamentos.Services;
using MedFacil.Domain.Prontuarios.Auditoria;
using MedFacil.Domain.Prontuarios.Services;

namespace MedFacil.API.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDomain(this IServiceCollection services)
    {
        services.AddScoped<ConsultaFactoryCreator, PrimeiraConsultaFactoryConcreteCreator>();
        services.AddScoped<ConsultaFactoryCreator, RetornoFactoryConcreteCreator>();
        services.AddScoped<ConsultaFactoryResolver>();
        services.AddScoped<IDisponibilidadeAgendaService, DisponibilidadeAgendaService>();
        services.AddScoped<IAgendamentoService, AgendamentoService>();
        services.AddScoped<IRemarcacaoService, RemarcacaoService>();
        services.AddScoped<ICobrancaStrategy, CobrancaRetornoGratuitoConcreteStrategy>();
        services.AddScoped<ICobrancaStrategy, CobrancaConvenioConcreteStrategy>();
        services.AddScoped<ICobrancaStrategy, CobrancaParticularConcreteStrategy>();
        services.AddScoped<CalculadoraCobrancaContext>();
        services.AddScoped<ICobrancaService, CobrancaService>();
        services.AddScoped<IRegistroPagamentoService, RegistroPagamentoService>();
        services.AddScoped<ICadastroPacienteService, CadastroPacienteService>();
        services.AddScoped<IDomainEventObserver<ConsultaAgendada>, ProgramarLembreteAoAgendarConcreteObserver>();
        services.AddScoped<IDomainEventObserver<ConsultaRemarcada>, ReprogramarLembreteAoRemarcarConcreteObserver>();
        services.AddScoped<IDomainEventObserver<ConsultaCancelada>, CancelarLembreteAoCancelarConcreteObserver>();
        services.AddScoped<IDomainEventObserver<FaltaRegistrada>, CancelarLembreteAoRegistrarFaltaConcreteObserver>();
        services.AddScoped<INotificacaoService, NotificacaoService>();
        services.AddScoped<IRegistroAtendimentoService, RegistroAtendimentoService>();
        services.AddScoped<IAuditoriaProntuario, AuditoriaProntuario>();
        return services.AddAssistente();
    }

    private static IServiceCollection AddAssistente(this IServiceCollection services)
    {
        services.AddScoped<IHorariosLivresService, HorariosLivresService>();
        services.AddScoped<IAgendaCommand, ConfirmarConsultaConcreteCommand>();
        services.AddScoped<IAgendaCommand, CancelarConsultaConcreteCommand>();
        services.AddScoped<IAgendaCommand, RemarcarConsultaConcreteCommand>();
        services.AddScoped<AgendaCommandInvoker>();
        services.AddScoped<ITratamentoIntencaoStrategy, TratarConfirmacaoConcreteStrategy>();
        services.AddScoped<ITratamentoIntencaoStrategy, TratarCancelamentoConcreteStrategy>();
        services.AddScoped<ITratamentoIntencaoStrategy, TratarRemarcacaoConcreteStrategy>();
        services.AddScoped<ITratamentoIntencaoStrategy, TratarEscolhaHorarioConcreteStrategy>();
        services.AddScoped<ITratamentoIntencaoStrategy, TratarOutroConcreteStrategy>();
        services.AddScoped<TratamentoIntencaoResolver>();
        services.AddScoped<IAssistenteAgendamento, AssistenteAgendamento>();
        services.AddScoped<IDesfazimentoAcaoService, DesfazimentoAcaoService>();
        services.AddScoped<IDomainEventObserver<AssistenteRespondeu>, EnviarRespostaAoPacienteConcreteObserver>();
        return services;
    }

    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IVerificacaoCredenciaisService, VerificacaoCredenciaisService>();
        services.AddScoped<AutenticarUseCase>();
        services.AddScoped<CadastrarPacienteUseCase>();
        services.AddScoped<AtualizarPacienteUseCase>();
        services.AddScoped<BuscarPacientesUseCase>();
        services.AddScoped<ObterPacienteUseCase>();
        services.AddScoped<CadastrarMedicoUseCase>();
        services.AddScoped<AtualizarMedicoUseCase>();
        services.AddScoped<ListarMedicosUseCase>();
        services.AddScoped<CadastrarConvenioUseCase>();
        services.AddScoped<DesativarConvenioUseCase>();
        services.AddScoped<ListarConveniosUseCase>();
        services.AddScoped<AgendarConsultaUseCase>();
        services.AddScoped<ConfirmarConsultaUseCaseConcreteClass>();
        services.AddScoped<RemarcarConsultaUseCase>();
        services.AddScoped<CancelarConsultaUseCaseConcreteClass>();
        services.AddScoped<RegistrarFaltaUseCaseConcreteClass>();
        services.AddScoped<RealizarConsultaUseCaseConcreteClass>();
        services.AddScoped<ConsultarAgendaDoDiaUseCase>();
        services.AddScoped<CalcularCobrancaUseCase>();
        services.AddScoped<RegistrarPagamentoUseCase>();
        services.AddScoped<IEnvioLembreteService, EnvioLembreteService>();
        services.AddScoped<EnviarLembretesPendentesUseCase>();
        services.AddScoped<IAberturaConversaService, AberturaConversaService>();
        services.AddScoped<IConversaService, ConversaService>();
        services.AddScoped<ResponderMensagemUseCase>();
        services.AddScoped<ListarConversasUseCase>();
        services.AddScoped<ObterConversaUseCase>();
        services.AddScoped<DesfazerAcaoUseCase>();
        services.AddScoped<ListarAlertasFaltasUseCase>();
        return services.AddProntuario();
    }

    private static IServiceCollection AddProntuario(this IServiceCollection services)
    {
        services.AddScoped<IContextoAtendimento, ContextoAtendimento>();
        services.AddScoped<ObterProntuarioUseCase>();
        services.AddScoped<AtualizarAntecedentesUseCase>();
        services.AddScoped<ExcluirProntuarioUseCase>();
        services.AddScoped<ListarAcessosUseCase>();
        services.AddScoped<RegistrarAtendimentoUseCase>();
        services.AddScoped<EditarAtendimentoUseCaseConcreteClass>();
        services.AddScoped<ExcluirAtendimentoUseCaseConcreteClass>();
        services.AddScoped<FinalizarAtendimentoUseCaseConcreteClass>();
        services.AddScoped<AdicionarAdendoUseCaseConcreteClass>();
        return services;
    }
}
