using MedFacil.API.Autorizacao;
using MedFacil.Application.Assistente;

namespace MedFacil.API.Endpoints.Assistente;

public static class ConversaEndpoints
{
    public static IEndpointRouteBuilder MapConversaEndpoints(this IEndpointRouteBuilder rotas)
    {
        var conversas = rotas.MapGroup("/api/conversas").WithTags("Conversas").RequireAuthorization(Politicas.Secretaria);
        conversas.MapGet("/", Listar);
        conversas.MapGet("/{id:guid}", Obter);
        conversas.MapPost("/{id:guid}/acoes/{acaoId:guid}/desfazer", Desfazer);
        return rotas;
    }

    private static Task<IReadOnlyList<ConversaOutput>> Listar(string? etapa, ListarConversasUseCase useCase) =>
        useCase.Executar(new FiltroConversas(etapa));

    private static Task<ConversaOutput> Obter(Guid id, ObterConversaUseCase useCase) => useCase.Executar(id);

    private static Task<AcaoOutput> Desfazer([AsParameters] DesfazerAcaoRequest request, DesfazerAcaoUseCase useCase) =>
        useCase.Executar(new DesfazerAcaoInput(request.Id, request.AcaoId));
}
