using System.Text.Json.Serialization;
using MedFacil.API.Autorizacao;
using MedFacil.API.DependencyInjection;
using MedFacil.API.Endpoints.Acesso;
using MedFacil.API.Endpoints.Assistente;
using MedFacil.API.Endpoints.Cobrancas;
using MedFacil.API.Endpoints.Consultas;
using MedFacil.API.Endpoints.Convenios;
using MedFacil.API.Endpoints.Lembretes;
using MedFacil.API.Endpoints.Medicos;
using MedFacil.API.Endpoints.Pacientes;
using MedFacil.API.Endpoints.Prontuarios;
using MedFacil.API.Errors;
using MedFacil.API.Workers;
using MedFacil.Infrastructure;
using MedFacil.Infrastructure.ServicoIA;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.Configure<RouteHandlerOptions>(options => options.ThrowOnBadRequest = false);
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false));
    options.SerializerOptions.RespectRequiredConstructorParameters = true;
});
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddDomain();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration.GetConnectionString("MedFacil")!);
builder.Services.AddAutenticacao(builder.Configuration);
builder.Services.AddServicoIA(builder.Configuration.GetSection(ServicoIAOptions.Secao).Get<ServicoIAOptions>() ?? new ServicoIAOptions());
builder.Services.Configure<LembretesOptions>(builder.Configuration.GetSection(LembretesOptions.Secao));
builder.Services.AddHostedService<LembreteWorker>();

var app = builder.Build();

app.UseExceptionHandler(errorApp => errorApp.Run(DomainExceptionHandler.Handle));

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().AllowAnonymous();
    app.MapNotificacoesSimuladasEndpoints();
    app.Services.ApplyMigrations();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapAuthEndpoints();
app.MapConsultaEndpoints();
app.MapAgendaEndpoints();
app.MapCobrancaEndpoints();
app.MapLembreteEndpoints();
app.MapAssistenteEndpoints();
app.MapConversaEndpoints();
app.MapPacienteEndpoints();
app.MapMedicoEndpoints();
app.MapConvenioEndpoints();
app.MapProntuarioEndpoints();
app.MapAtendimentoEndpoints();

app.Run();

public partial class Program;
