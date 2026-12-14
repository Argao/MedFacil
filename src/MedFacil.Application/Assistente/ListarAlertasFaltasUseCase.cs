namespace MedFacil.Application.Assistente;

public sealed class ListarAlertasFaltasUseCase(IHistoricoFaltasQuery historicoFaltas)
{
    public Task<IReadOnlyList<AlertaFaltasOutput>> Executar() => historicoFaltas.ListarAlertas();
}
