using MedFacil.API.Autorizacao;
using MedFacil.Application.Assistente;
using MedFacil.Domain.Assistente;
using MedFacil.Domain.Common;

namespace MedFacil.API.Endpoints.Assistente;

public static class AssistenteEndpoints
{
    public static IEndpointRouteBuilder MapAssistenteEndpoints(this IEndpointRouteBuilder rotas)
    {
        var assistente = rotas.MapGroup("/api/assistente").WithTags("Assistente");
        assistente.MapPost("/mensagens", Responder).AllowAnonymous().AddEndpointFilter<ChaveIntegracaoFilter>();
        assistente.MapGet("/alertas-faltas", ListarAlertas).RequireAuthorization(Politicas.Secretaria);
        return rotas;
    }

    private static Task<RespostaAssistenteOutput> Responder([AsParameters] MensagemRequest request, ResponderMensagemUseCase useCase) =>
        useCase.Executar(new MensagemRecebida
        {
            Telefone = request.Corpo.Telefone,
            Texto = request.Corpo.Texto,
            RecebidaEm = request.Relogio.AgoraLocal(),
        });

    private static Task<IReadOnlyList<AlertaFaltasOutput>> ListarAlertas(ListarAlertasFaltasUseCase useCase) => useCase.Executar();
}
