namespace MedFacil.Domain.Consultas.Services;

public interface IAgendamentoService
{
    Task<Consulta> Agendar(DadosAgendamento dados);
}
