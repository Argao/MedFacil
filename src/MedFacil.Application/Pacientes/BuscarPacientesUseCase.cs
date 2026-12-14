namespace MedFacil.Application.Pacientes;

public sealed class BuscarPacientesUseCase(IPacienteQuery pacientes)
{
    public Task<IReadOnlyList<PacienteOutput>> Executar(string nome) => pacientes.BuscarPorNome(nome.Trim());
}
