namespace MedFacil.Application.Assistente;

public interface IHistoricoFaltasQuery
{
    Task<bool> TemHistoricoDeFaltas(Guid pacienteId);

    Task<IReadOnlyList<AlertaFaltasOutput>> ListarAlertas();
}
