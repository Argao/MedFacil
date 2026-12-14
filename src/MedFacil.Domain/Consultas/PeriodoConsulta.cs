namespace MedFacil.Domain.Consultas;

public sealed record PeriodoConsulta
{
    public DateTime Inicio { get; }

    public DateTime Fim { get; }

    public DateOnly Dia => DateOnly.FromDateTime(Inicio);

    private PeriodoConsulta(DateTime inicio, DateTime fim)
    {
        Inicio = inicio;
        Fim = fim;
    }

    public static PeriodoConsulta Criar(DateTime inicio, TimeSpan duracao)
    {
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(duracao, TimeSpan.Zero);
        return new PeriodoConsulta(inicio, inicio + duracao);
    }

    public bool SobrepoeA(PeriodoConsulta outro) => Inicio < outro.Fim && outro.Inicio < Fim;

    public TimeSpan AntecedenciaEm(DateTime agora) => Inicio - agora;

    public void GarantirQueNaoEstaNoPassado(DateTime agora)
    {
        if (Inicio < agora)
            throw new AgendamentoNoPassadoException(Inicio);
    }
}
