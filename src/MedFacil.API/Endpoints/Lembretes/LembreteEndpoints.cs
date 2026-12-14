using MedFacil.API.Autorizacao;
using MedFacil.Application.Lembretes;
using MedFacil.Domain.Common;
using MedFacil.Infrastructure.Notificacoes.Simulacao;

namespace MedFacil.API.Endpoints.Lembretes;

public static class LembreteEndpoints
{
    public static IEndpointRouteBuilder MapLembreteEndpoints(this IEndpointRouteBuilder rotas)
    {
        rotas.MapPost("/api/lembretes/envios", EnviarPendentes).WithTags("Lembretes").RequireAuthorization(Politicas.Secretaria);
        return rotas;
    }

    public static IEndpointRouteBuilder MapNotificacoesSimuladasEndpoints(this IEndpointRouteBuilder rotas)
    {
        rotas.MapGet("/api/notificacoes/simuladas", ListarSimuladas).WithTags("Lembretes").RequireAuthorization(Politicas.Secretaria);
        return rotas;
    }

    private static Task<EnvioLembretesOutput> EnviarPendentes(EnviarLembretesPendentesUseCase useCase, TimeProvider relogio) =>
        useCase.Executar(relogio.AgoraLocal());

    private static IReadOnlyList<NotificacaoSimulada> ListarSimuladas(CaixaSaidaSimulada caixaSaida) => caixaSaida.Enviadas;
}
