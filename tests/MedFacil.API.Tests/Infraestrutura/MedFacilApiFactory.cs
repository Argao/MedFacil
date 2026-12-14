using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using MedFacil.Infrastructure.Notificacoes.Simulacao;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;

namespace MedFacil.API.Tests.Infraestrutura;

public sealed class MedFacilApiFactory : WebApplicationFactory<Program>
{
    public static readonly DateTime SextaAsOito = new(2026, 12, 4, 8, 0, 0);

    private readonly string _connectionString = $"Data Source=medfacil-{Guid.NewGuid():N};Mode=Memory;Cache=Shared";

    private readonly SqliteConnection _conexaoMantida;

    public MedFacilApiFactory()
    {
        _conexaoMantida = new SqliteConnection(_connectionString);
        _conexaoMantida.Open();
    }

    public FakeTimeProvider Relogio { get; } = new(new DateTimeOffset(SextaAsOito, TimeSpan.Zero));

    public CaixaSaidaSimulada CaixaSaida => Services.GetRequiredService<CaixaSaidaSimulada>();

    public void AjustarRelogioPara(DateTime agora) => Relogio.SetUtcNow(new DateTimeOffset(agora, TimeSpan.Zero));

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.UseSetting("ConnectionStrings:MedFacil", _connectionString);
        builder.UseSetting("Lembretes:EnvioAutomatico", "false");
        builder.ConfigureTestServices(services => services.AddSingleton<TimeProvider>(Relogio));
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        _conexaoMantida.Dispose();
    }
}
