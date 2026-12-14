using MedFacil.Domain.Assistente.IA;

namespace MedFacil.Domain.Tests.Fakes;

public sealed class ServicoIAFake : IServicoIAAdapter
{
    private readonly Func<InterpretacaoMensagem> _resposta;

    private readonly List<ContextoInterpretacao> _contextos = [];

    private ServicoIAFake(Func<InterpretacaoMensagem> resposta) => _resposta = resposta;

    public IReadOnlyList<ContextoInterpretacao> Contextos => _contextos;

    public static ServicoIAFake Responde(IntencaoPaciente intencao, int? horarioEscolhido = null) =>
        new(() => new InterpretacaoMensagem(intencao, horarioEscolhido));

    public static ServicoIAFake Indisponivel() => new(() => throw new ServicoIAIndisponivelException("tempo esgotado"));

    public Task<InterpretacaoMensagem> Interpretar(ContextoInterpretacao contexto)
    {
        _contextos.Add(contexto);
        return Task.FromResult(_resposta());
    }
}
