namespace MedFacil.Domain.Convenios;

public interface IConvenioRepository
{
    Task<Convenio?> ObterPorId(Guid id);

    Task<IReadOnlyList<Convenio>> Listar();

    Task Adicionar(Convenio convenio);

    Task Atualizar(Convenio convenio);
}
