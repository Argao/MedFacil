namespace MedFacil.Domain.Lembretes.Situacoes;

public static class SituacoesLembrete
{
    public static readonly SituacaoLembreteState Pendente = new SituacaoLembretePendenteConcreteState();

    public static readonly SituacaoLembreteState Enviado = new SituacaoLembreteEnviadoConcreteState();

    public static readonly SituacaoLembreteState Cancelado = new SituacaoLembreteCanceladoConcreteState();

    private static readonly IReadOnlyDictionary<string, SituacaoLembreteState> PorNome =
        new[] { Pendente, Enviado, Cancelado }.ToDictionary(situacao => situacao.Nome);

    public static SituacaoLembreteState DoNome(string nome) =>
        PorNome.TryGetValue(nome, out var situacao)
            ? situacao
            : throw new ArgumentException($"Situação de lembrete desconhecida: {nome}.", nameof(nome));
}
