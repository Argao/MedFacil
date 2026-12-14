using MedFacil.API.Autorizacao;
using MedFacil.Application.Cobrancas;

namespace MedFacil.API.Endpoints.Cobrancas;

public static class CobrancaEndpoints
{
    public static IEndpointRouteBuilder MapCobrancaEndpoints(this IEndpointRouteBuilder rotas)
    {
        var consultas = rotas.MapGroup("/api/consultas/{id:guid}").WithTags("Cobrança").RequireAuthorization(Politicas.Secretaria);
        consultas.MapGet("/cobranca", CalcularCobranca);
        consultas.MapPost("/pagamento", RegistrarPagamento);
        return rotas;
    }

    private static Task<CobrancaOutput> CalcularCobranca(
        [AsParameters] CobrancaRequest request,
        CalcularCobrancaUseCase useCase) =>
        useCase.Executar(new CobrancaInput(request.Id, request.PorConvenio));

    private static async Task<IResult> RegistrarPagamento(
        [AsParameters] PagamentoRequest request,
        RegistrarPagamentoUseCase useCase)
    {
        var pagamento = await useCase.Executar(new RegistrarPagamentoInput(request.Id, request.Corpo.Forma));
        return Results.Created((string?)null, pagamento);
    }
}
