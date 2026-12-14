namespace MedFacil.Application.Medicos;

public interface IMedicoQuery
{
    Task<IReadOnlyList<MedicoOutput>> Listar();
}
