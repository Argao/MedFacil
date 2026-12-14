using MedFacil.API.Autorizacao;
using MedFacil.Application.Pacientes;

namespace MedFacil.API.Endpoints.Pacientes;

public static class PacienteEndpoints
{
    public static IEndpointRouteBuilder MapPacienteEndpoints(this IEndpointRouteBuilder rotas)
    {
        var pacientes = rotas.MapGroup("/api/pacientes").WithTags("Pacientes");
        pacientes.MapPost("/", Cadastrar).RequireAuthorization(Politicas.Secretaria);
        pacientes.MapPut("/{id:guid}", Atualizar).RequireAuthorization(Politicas.Secretaria);
        pacientes.MapGet("/", Buscar).RequireAuthorization(Politicas.Equipe);
        pacientes.MapGet("/{id:guid}", Obter).RequireAuthorization(Politicas.Equipe);
        return rotas;
    }

    private static async Task<IResult> Cadastrar(PacienteInput input, CadastrarPacienteUseCase useCase)
    {
        var paciente = await useCase.Executar(input);
        return Results.Created($"/api/pacientes/{paciente.Id}", paciente);
    }

    private static Task<PacienteOutput> Atualizar([AsParameters] PacienteRequest request, AtualizarPacienteUseCase useCase) =>
        useCase.Executar(new AtualizarPacienteInput(request.Id, request.Corpo));

    private static Task<IReadOnlyList<PacienteOutput>> Buscar(BuscarPacientesUseCase useCase, string? nome) =>
        useCase.Executar(nome ?? string.Empty);

    private static Task<PacienteOutput> Obter(Guid id, ObterPacienteUseCase useCase) => useCase.Executar(id);
}
