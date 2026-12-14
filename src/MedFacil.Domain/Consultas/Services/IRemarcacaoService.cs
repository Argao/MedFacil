namespace MedFacil.Domain.Consultas.Services;

public interface IRemarcacaoService
{
    Task Remarcar(Consulta consulta, DateTime novoInicio);
}
