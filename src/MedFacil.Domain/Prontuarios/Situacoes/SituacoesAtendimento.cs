namespace MedFacil.Domain.Prontuarios.Situacoes;

public static class SituacoesAtendimento
{
    public static readonly SituacaoAtendimentoState EmEdicao = new SituacaoAtendimentoEmEdicaoConcreteState();

    public static readonly SituacaoAtendimentoState Finalizado = new SituacaoAtendimentoFinalizadoConcreteState();

    private static readonly IReadOnlyDictionary<string, SituacaoAtendimentoState> PorNome =
        new[] { EmEdicao, Finalizado }.ToDictionary(situacao => situacao.Nome);

    public static SituacaoAtendimentoState DoNome(string nome) =>
        PorNome.TryGetValue(nome, out var situacao)
            ? situacao
            : throw new ArgumentException($"Situação de atendimento desconhecida: {nome}.", nameof(nome));
}
