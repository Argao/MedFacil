namespace MedFacil.Domain.Assistente.Etapas;

public static class EtapasConversa
{
    public static readonly EtapaConversaState AguardandoResposta = new EtapaAguardandoRespostaConcreteState();

    public static readonly EtapaConversaState AguardandoEscolha = new EtapaAguardandoEscolhaConcreteState();

    public static readonly EtapaConversaState Encerrada = new EtapaEncerradaConcreteState();

    public static readonly EtapaConversaState Encaminhada = new EtapaEncaminhadaConcreteState();

    public static readonly IReadOnlyList<EtapaConversaState> Ativas = [AguardandoResposta, AguardandoEscolha];

    private static readonly IReadOnlyDictionary<string, EtapaConversaState> PorNome =
        new[] { AguardandoResposta, AguardandoEscolha, Encerrada, Encaminhada }.ToDictionary(etapa => etapa.Nome);

    public static EtapaConversaState DoNome(string nome) =>
        PorNome.TryGetValue(nome, out var etapa)
            ? etapa
            : throw new ArgumentException($"Etapa de conversa desconhecida: {nome}.", nameof(nome));
}
