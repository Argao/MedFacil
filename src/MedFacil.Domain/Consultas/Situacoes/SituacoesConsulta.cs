namespace MedFacil.Domain.Consultas.Situacoes;

public static class SituacoesConsulta
{
    public static readonly SituacaoConsultaState Agendada = new SituacaoAgendadaConcreteState();

    public static readonly SituacaoConsultaState Confirmada = new SituacaoConfirmadaConcreteState();

    public static readonly SituacaoConsultaState Realizada = new SituacaoRealizadaConcreteState();

    public static readonly SituacaoConsultaState Cancelada = new SituacaoCanceladaConcreteState();

    public static readonly SituacaoConsultaState Falta = new SituacaoFaltaConcreteState();

    private static readonly IReadOnlyDictionary<string, SituacaoConsultaState> PorNome =
        new[] { Agendada, Confirmada, Realizada, Cancelada, Falta }.ToDictionary(situacao => situacao.Nome);

    public static SituacaoConsultaState DoNome(string nome) =>
        PorNome.TryGetValue(nome, out var situacao)
            ? situacao
            : throw new ArgumentException($"Situação de consulta desconhecida: {nome}.", nameof(nome));
}
