namespace MedFacil.Application.Pacientes;

public interface IPacienteQuery
{
    Task<IReadOnlyList<PacienteOutput>> BuscarPorNome(string nome);

    Task<PacienteOutput?> Obter(Guid id);
}
