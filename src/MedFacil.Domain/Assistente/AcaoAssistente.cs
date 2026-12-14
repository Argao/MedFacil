namespace MedFacil.Domain.Assistente;

public sealed class AcaoAssistente
{
    public Guid Id { get; private init; } = Guid.NewGuid();

    public required TipoAcao Tipo { get; init; }

    public required DateTime ExecutadaEm { get; init; }

    public Guid? ConsultaId { get; init; }

    public DateTime? InicioAnterior { get; init; }

    public DateTime? InicioNovo { get; init; }

    public DateTime? DesfeitaEm { get; private set; }

    public bool FoiDesfeita => DesfeitaEm is not null;

    public void GarantirQueAindaNaoFoiDesfeita()
    {
        if (FoiDesfeita)
            throw new AcaoJaDesfeitaException(Id);
    }

    internal void MarcarDesfeita(DateTime em)
    {
        GarantirQueAindaNaoFoiDesfeita();
        DesfeitaEm = em;
    }
}
