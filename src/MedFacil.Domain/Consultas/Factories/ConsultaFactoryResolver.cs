namespace MedFacil.Domain.Consultas.Factories;

public sealed class ConsultaFactoryResolver(IEnumerable<ConsultaFactoryCreator> factories)
{
    private readonly IReadOnlyDictionary<TipoConsulta, ConsultaFactoryCreator> _porTipo =
        factories.ToDictionary(factory => factory.Tipo);

    public ConsultaFactoryCreator Para(TipoConsulta tipo) =>
        _porTipo.TryGetValue(tipo, out var factory)
            ? factory
            : throw new ArgumentOutOfRangeException(nameof(tipo), tipo, "Nenhuma factory registrada para o tipo.");
}
