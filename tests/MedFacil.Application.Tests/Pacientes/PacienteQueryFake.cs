using MedFacil.Application.Pacientes;
using MedFacil.Domain.Tests.Fakes;

namespace MedFacil.Application.Tests.Pacientes;

public sealed class PacienteQueryFake(PacienteRepositoryFake pacientes) : IPacienteQuery
{
    public Task<IReadOnlyList<PacienteOutput>> BuscarPorNome(string nome) =>
        Task.FromResult<IReadOnlyList<PacienteOutput>>(pacientes.Pacientes
            .Where(paciente => paciente.Nome.Contains(nome, StringComparison.OrdinalIgnoreCase))
            .Select(PacienteOutput.De)
            .ToList());

    public Task<PacienteOutput?> Obter(Guid id) =>
        Task.FromResult(pacientes.Pacientes.Where(paciente => paciente.Id == id).Select(PacienteOutput.De).FirstOrDefault());
}
