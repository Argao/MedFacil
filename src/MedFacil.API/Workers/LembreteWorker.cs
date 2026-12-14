using MedFacil.Application.Lembretes;
using MedFacil.Domain.Common;
using Microsoft.Extensions.Options;

namespace MedFacil.API.Workers;

public sealed class LembreteWorker(IServiceProvider servicos, IOptions<LembretesOptions> opcoes) : BackgroundService
{
    private readonly TimeProvider _relogio = servicos.GetRequiredService<TimeProvider>();

    private readonly ILogger<LembreteWorker> _logger = servicos.GetRequiredService<ILogger<LembreteWorker>>();

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!opcoes.Value.EnvioAutomatico)
            return;

        using var temporizador = new PeriodicTimer(opcoes.Value.Intervalo, _relogio);
        while (await temporizador.WaitForNextTickAsync(stoppingToken))
            await EnviarPendentes();
    }

    private async Task EnviarPendentes()
    {
        try
        {
            using var escopo = servicos.CreateScope();
            var useCase = escopo.ServiceProvider.GetRequiredService<EnviarLembretesPendentesUseCase>();
            var resultado = await useCase.Executar(_relogio.AgoraLocal());
            _logger.LogInformation("Lembretes enviados: {Enviados}", resultado.Enviados);
        }
        catch (Exception erro)
        {
            _logger.LogError(erro, "Falha ao enviar os lembretes pendentes.");
        }
    }
}
