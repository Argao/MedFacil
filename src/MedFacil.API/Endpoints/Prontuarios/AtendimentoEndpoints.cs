using MedFacil.API.Autorizacao;
using MedFacil.Application.Prontuarios;

namespace MedFacil.API.Endpoints.Prontuarios;

public static class AtendimentoEndpoints
{
    public static IEndpointRouteBuilder MapAtendimentoEndpoints(this IEndpointRouteBuilder rotas)
    {
        var atendimento = rotas.MapGroup("/api/consultas/{id:guid}/atendimento")
            .WithTags("Atendimento")
            .RequireAuthorization(Politicas.Medico);
        atendimento.MapPost("/", Registrar);
        atendimento.MapPut("/", Editar);
        atendimento.MapDelete("/", Excluir);
        atendimento.MapPost("/finalizacao", Finalizar);
        atendimento.MapPost("/adendos", AdicionarAdendo);
        return rotas;
    }

    private static async Task<IResult> Registrar([AsParameters] AtendimentoRequest request, RegistrarAtendimentoUseCase useCase)
    {
        var atendimento = await useCase.Executar(new AtendimentoInput(request.Id, request.Corpo));
        return Results.Created($"/api/consultas/{request.Id}/atendimento", atendimento);
    }

    private static Task<ProntuarioOutput> Editar([AsParameters] AtendimentoRequest request, EditarAtendimentoUseCaseConcreteClass useCase) =>
        useCase.Executar(new AtendimentoInput(request.Id, request.Corpo));

    private static async Task<IResult> Excluir(Guid id, ExcluirAtendimentoUseCaseConcreteClass useCase)
    {
        await useCase.Executar(id);
        return Results.NoContent();
    }

    private static Task<ProntuarioOutput> Finalizar(Guid id, FinalizarAtendimentoUseCaseConcreteClass useCase) => useCase.Executar(id);

    private static async Task<IResult> AdicionarAdendo([AsParameters] AdendoRequest request, AdicionarAdendoUseCaseConcreteClass useCase)
    {
        var prontuario = await useCase.Executar(new AdendoInput(request.Id, request.Corpo.Texto));
        return Results.Created($"/api/consultas/{request.Id}/atendimento", prontuario);
    }
}
