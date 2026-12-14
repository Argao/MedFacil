namespace MedFacil.Domain.Medicos;

public sealed record FaixaHorario
{
    public TimeOnly Inicio { get; }

    public TimeOnly Fim { get; }

    private FaixaHorario(TimeOnly inicio, TimeOnly fim)
    {
        Inicio = inicio;
        Fim = fim;
    }

    public static FaixaHorario Criar(TimeOnly inicio, TimeOnly fim)
    {
        if (fim <= inicio)
            throw new FaixaHorarioInvalidaException(inicio, fim);
        return new FaixaHorario(inicio, fim);
    }

    public bool Contem(TimeOnly inicio, TimeOnly fim) => Inicio <= inicio && inicio < fim && fim <= Fim;

    public IEnumerable<TimeOnly> IniciosCom(TimeSpan duracao)
    {
        var quantidade = (int)((Fim - Inicio) / duracao);
        return Enumerable.Range(0, quantidade).Select(indice => Inicio.Add(duracao * indice));
    }
}
