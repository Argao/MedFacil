namespace MedFacil.Domain.Medicos;

public interface IMedicoRepository
{
    Task<Medico?> ObterPorId(Guid id);

    Task Adicionar(Medico medico);

    Task Atualizar(Medico medico);
}
