using MedFacil.API.Autorizacao;
using MedFacil.Application.Medicos;

namespace MedFacil.API.Endpoints.Medicos;

public static class MedicoEndpoints
{
    public static IEndpointRouteBuilder MapMedicoEndpoints(this IEndpointRouteBuilder rotas)
    {
        var medicos = rotas.MapGroup("/api/medicos").WithTags("Médicos");
        medicos.MapPost("/", Cadastrar).RequireAuthorization(Politicas.Secretaria);
        medicos.MapPut("/{id:guid}", Atualizar).RequireAuthorization(Politicas.Secretaria);
        medicos.MapGet("/", Listar).RequireAuthorization(Politicas.Equipe);
        return rotas;
    }

    private static async Task<IResult> Cadastrar(MedicoInput input, CadastrarMedicoUseCase useCase)
    {
        var medico = await useCase.Executar(input);
        return Results.Created($"/api/medicos/{medico.Id}", medico);
    }

    private static Task<MedicoOutput> Atualizar([AsParameters] MedicoRequest request, AtualizarMedicoUseCase useCase) =>
        useCase.Executar(new AtualizarMedicoInput(request.Id, request.Corpo));

    private static Task<IReadOnlyList<MedicoOutput>> Listar(ListarMedicosUseCase useCase) => useCase.Executar();
}
