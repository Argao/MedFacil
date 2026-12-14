using MedFacil.Domain.Assistente;
using MedFacil.Domain.Common;
using MedFacil.Domain.Consultas;
using MedFacil.Domain.Pacientes;
using MedFacil.Domain.Pagamentos;
using MedFacil.Domain.Prontuarios;
using MedFacil.Domain.Usuarios;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http.Features;

namespace MedFacil.API.Errors;

public static class DomainExceptionHandler
{
    private static readonly IReadOnlyDictionary<Type, int> StatusPorExcecao = new Dictionary<Type, int>
    {
        [typeof(EntidadeNaoEncontradaException)] = StatusCodes.Status404NotFound,
        [typeof(HorarioIndisponivelException)] = StatusCodes.Status409Conflict,
        [typeof(PagamentoJaRegistradoException)] = StatusCodes.Status409Conflict,
        [typeof(AcaoJaDesfeitaException)] = StatusCodes.Status409Conflict,
        [typeof(CpfJaCadastradoException)] = StatusCodes.Status409Conflict,
        [typeof(CredenciaisInvalidasException)] = StatusCodes.Status401Unauthorized,
        [typeof(ConsultaDeOutroMedicoException)] = StatusCodes.Status403Forbidden,
        [typeof(AcessoNegadoException)] = StatusCodes.Status403Forbidden,
        [typeof(AtendimentoJaRegistradoException)] = StatusCodes.Status409Conflict,
        [typeof(AtendimentoDeOutroMedicoException)] = StatusCodes.Status403Forbidden,
    };

    public static Task Handle(HttpContext context)
    {
        var erro = context.Features.GetRequiredFeature<IExceptionHandlerFeature>().Error;
        return ParaProblema(erro).ExecuteAsync(context);
    }

    private static IResult ParaProblema(Exception erro) =>
        erro is DomainException
            ? Results.Problem(detail: erro.Message, statusCode: StatusDe(erro))
            : Results.Problem(statusCode: StatusCodes.Status500InternalServerError);

    private static int StatusDe(Exception erro) =>
        StatusPorExcecao.GetValueOrDefault(erro.GetType(), StatusCodes.Status422UnprocessableEntity);
}
