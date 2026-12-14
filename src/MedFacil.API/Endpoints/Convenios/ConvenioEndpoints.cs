using MedFacil.API.Autorizacao;
using MedFacil.Application.Convenios;

namespace MedFacil.API.Endpoints.Convenios;

public static class ConvenioEndpoints
{
    public static IEndpointRouteBuilder MapConvenioEndpoints(this IEndpointRouteBuilder rotas)
    {
        var convenios = rotas.MapGroup("/api/convenios").WithTags("Convênios");
        convenios.MapPost("/", Cadastrar).RequireAuthorization(Politicas.Secretaria);
        convenios.MapPost("/{id:guid}/desativacao", Desativar).RequireAuthorization(Politicas.Secretaria);
        convenios.MapGet("/", Listar).RequireAuthorization(Politicas.Equipe);
        return rotas;
    }

    private static async Task<IResult> Cadastrar(ConvenioInput input, CadastrarConvenioUseCase useCase)
    {
        var convenio = await useCase.Executar(input);
        return Results.Created($"/api/convenios/{convenio.Id}", convenio);
    }

    private static Task<ConvenioOutput> Desativar(Guid id, DesativarConvenioUseCase useCase) => useCase.Executar(id);

    private static Task<IReadOnlyList<ConvenioOutput>> Listar(ListarConveniosUseCase useCase) => useCase.Executar();
}
