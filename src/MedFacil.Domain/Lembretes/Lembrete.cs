using MedFacil.Domain.Lembretes.Situacoes;

namespace MedFacil.Domain.Lembretes;

public sealed class Lembrete
{
    private static readonly TimeSpan Antecedencia = TimeSpan.FromHours(24);

    public Guid Id { get; private set; }

    public Guid ConsultaId { get; private set; }

    public DateTime EnviarEm { get; private set; }

    public SituacaoLembreteState Situacao { get; private set; } = SituacoesLembrete.Pendente;

    public DateTime? EnviadoEm { get; private set; }

    private Lembrete()
    {
    }

    public static Lembrete Programar(ProgramacaoLembrete programacao)
    {
        var enviarEm = programacao.InicioConsulta - Antecedencia;
        return new Lembrete
        {
            Id = Guid.NewGuid(),
            ConsultaId = programacao.ConsultaId,
            EnviarEm = enviarEm > programacao.Agora ? enviarEm : programacao.Agora,
        };
    }

    public void MarcarEnviado(DateTime agora)
    {
        Situacao = Situacao.Enviar();
        EnviadoEm = agora;
    }

    public void Cancelar() => Situacao = Situacao.Cancelar();
}
