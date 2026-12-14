using Anthropic;
using MedFacil.Domain.Assistente.IA;
using Microsoft.Extensions.DependencyInjection;

namespace MedFacil.Infrastructure.ServicoIA;

public static class ProvedoresServicoIA
{
    public const string Simulado = "Simulado";

    public const string Claude = "Claude";

    private static readonly IReadOnlyDictionary<string, Action<IServiceCollection>> Registros =
        new Dictionary<string, Action<IServiceCollection>>
        {
            [Simulado] = services => services.AddSingleton<IServicoIAAdapter, ServicoIASimulado>(),
            [Claude] = services => services
                .AddSingleton(provider => new AnthropicClient { Timeout = provider.GetRequiredService<ServicoIAOptions>().TempoLimite })
                .AddSingleton<IServicoIAAdapter, ClaudeServicoIAConcreteAdapter>(),
        };

    public static IServiceCollection AddServicoIA(this IServiceCollection services, ServicoIAOptions opcoes)
    {
        var registrar = Registros.GetValueOrDefault(opcoes.Provedor)
            ?? throw new InvalidOperationException($"Provedor de IA desconhecido: {opcoes.Provedor}.");
        registrar(services.AddSingleton(opcoes));
        return services;
    }
}
