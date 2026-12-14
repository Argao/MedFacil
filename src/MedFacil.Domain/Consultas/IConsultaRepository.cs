namespace MedFacil.Domain.Consultas;

public interface IConsultaRepository
{
    Task<Consulta?> ObterPorId(Guid id);

    Task<IReadOnlyList<Consulta>> ListarDoMedicoNoDia(Guid medicoId, DateOnly dia);

    Task Adicionar(Consulta consulta);

    Task Atualizar(Consulta consulta);
}
