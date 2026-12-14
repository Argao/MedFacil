using MedFacil.API.Autorizacao;
using MedFacil.Application.Prontuarios;

namespace MedFacil.API.Endpoints.Prontuarios;

public static class ProntuarioEndpoints
{
    public static IEndpointRouteBuilder MapProntuarioEndpoints(this IEndpointRouteBuilder rotas)
    {
        var prontuario = rotas.MapGroup("/api/pacientes/{id:guid}/prontuario")
            .WithTags("Prontuário")
            .RequireAuthorization(Politicas.Medico);
        prontuario.MapGet("/", Obter);
        prontuario.MapDelete("/", Excluir);
        prontuario.MapPut("/antecedentes", AtualizarAntecedentes);
        prontuario.MapGet("/acessos", ListarAcessos);
        return rotas;
    }

    private static Task<ProntuarioOutput> Obter(Guid id, ObterProntuarioUseCase useCase) => useCase.Executar(id);

    private static async Task<IResult> Excluir(Guid id, ExcluirProntuarioUseCase useCase)
    {
        await useCase.Executar(id);
        return Results.NoContent();
    }

    private static Task<ProntuarioOutput> AtualizarAntecedentes([AsParameters] AntecedentesRequest request, AtualizarAntecedentesUseCase useCase) =>
        useCase.Executar(new AtualizarAntecedentesInput(request.Id, request.Corpo));

    private static Task<IReadOnlyList<AcessoProntuarioOutput>> ListarAcessos(Guid id, ListarAcessosUseCase useCase) => useCase.Executar(id);
}
