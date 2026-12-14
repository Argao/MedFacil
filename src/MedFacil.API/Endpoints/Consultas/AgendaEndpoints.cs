using MedFacil.API.Autorizacao;
using MedFacil.Application.Agendamento;

namespace MedFacil.API.Endpoints.Consultas;

public static class AgendaEndpoints
{
    public static IEndpointRouteBuilder MapAgendaEndpoints(this IEndpointRouteBuilder rotas)
    {
        rotas.MapGet("/api/medicos/{medicoId:guid}/agenda", ConsultarAgendaDoDia).WithTags("Agenda").RequireAuthorization(Politicas.Equipe);
        return rotas;
    }

    private static Task<IReadOnlyList<ItemAgendaOutput>> ConsultarAgendaDoDia(
        [AsParameters] AgendaRequest request,
        ConsultarAgendaDoDiaUseCase useCase) =>
        useCase.Executar(new AgendaDoDiaInput(request.MedicoId, request.Data));
}
