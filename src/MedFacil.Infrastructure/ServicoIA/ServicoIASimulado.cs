using System.Text.RegularExpressions;
using MedFacil.Domain.Assistente.IA;

namespace MedFacil.Infrastructure.ServicoIA;

public sealed partial class ServicoIASimulado : IServicoIAAdapter
{
    private static readonly IReadOnlyList<(IntencaoPaciente Intencao, string[] Palavras)> PalavrasChave =
    [
        (IntencaoPaciente.Confirmar, ["confirmo", "confirmar", "confirmado", "sim"]),
        (IntencaoPaciente.Cancelar, ["cancelar", "cancela", "desmarcar"]),
        (IntencaoPaciente.Remarcar, ["remarcar", "trocar", "mudar", "adiar"]),
    ];

    public Task<InterpretacaoMensagem> Interpretar(ContextoInterpretacao contexto) =>
        Task.FromResult(int.TryParse(contexto.Mensagem.Trim(), out var numero)
            ? new InterpretacaoMensagem(IntencaoPaciente.EscolherHorario, numero)
            : new InterpretacaoMensagem(IntencaoDa(contexto.Mensagem), null));

    private static IntencaoPaciente IntencaoDa(string mensagem)
    {
        var palavras = SeparadorDePalavras().Split(mensagem.ToLowerInvariant());
        return PalavrasChave
            .Where(regra => regra.Palavras.Intersect(palavras).Any())
            .Select(regra => regra.Intencao)
            .DefaultIfEmpty(IntencaoPaciente.Outro)
            .First();
    }

    [GeneratedRegex(@"\W+")]
    private static partial Regex SeparadorDePalavras();
}
