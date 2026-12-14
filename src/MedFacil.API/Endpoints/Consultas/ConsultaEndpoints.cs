using MedFacil.API.Autorizacao;
using MedFacil.Application.Agendamento;

namespace MedFacil.API.Endpoints.Consultas;

public static class ConsultaEndpoints
{
    public static IEndpointRouteBuilder MapConsultaEndpoints(this IEndpointRouteBuilder rotas)
    {
        var consultas = rotas.MapGroup("/api/consultas").WithTags("Consultas");
        var secretaria = consultas.MapGroup("").RequireAuthorization(Politicas.Secretaria);
        secretaria.MapPost("/", Agendar);
        secretaria.MapPost("/{id:guid}/confirmacao", Confirmar);
        secretaria.MapPost("/{id:guid}/remarcacao", Remarcar);
        secretaria.MapPost("/{id:guid}/cancelamento", Cancelar);
        secretaria.MapPost("/{id:guid}/falta", RegistrarFalta);
        consultas.MapPost("/{id:guid}/realizacao", Realizar).RequireAuthorization(Politicas.Medico);
        return rotas;
    }

    private static async Task<IResult> Agendar(AgendarConsultaInput input, AgendarConsultaUseCase useCase)
    {
        var consulta = await useCase.Executar(input);
        return Results.Created((string?)null, consulta);
    }

    private static Task<ConsultaOutput> Confirmar(Guid id, ConfirmarConsultaUseCaseConcreteClass useCase) => useCase.Executar(id);

    private static Task<ConsultaOutput> Remarcar([AsParameters] RemarcacaoRequest request, RemarcarConsultaUseCase useCase) =>
        useCase.Executar(new RemarcarConsultaInput(request.Id, request.Corpo.NovoInicio));

    private static Task<ConsultaOutput> Cancelar(Guid id, CancelarConsultaUseCaseConcreteClass useCase) => useCase.Executar(id);

    private static Task<ConsultaOutput> RegistrarFalta(Guid id, RegistrarFaltaUseCaseConcreteClass useCase) => useCase.Executar(id);

    private static Task<ConsultaOutput> Realizar(Guid id, RealizarConsultaUseCaseConcreteClass useCase) => useCase.Executar(id);
}
