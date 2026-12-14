namespace MedFacil.Domain.Common.Eventos;

public abstract class AgregadoRaizSubject
{
    private readonly List<IDomainEvent> _eventos = [];

    public IReadOnlyCollection<IDomainEvent> Eventos => _eventos.AsReadOnly();

    public IReadOnlyCollection<IDomainEvent> RetirarEventos()
    {
        var retirados = _eventos.ToList();
        _eventos.Clear();
        return retirados;
    }

    protected void Registrar(IDomainEvent evento) => _eventos.Add(evento);
}
