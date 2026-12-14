using MedFacil.Domain.Pacientes;

namespace MedFacil.Domain.Tests.Fakes;

public sealed class PacienteRepositoryFake : IPacienteRepository
{
    private readonly HashSet<Guid> _ids = [];

    private readonly List<Paciente> _pacientes = [];

    public int Atualizacoes { get; private set; }

    public IReadOnlyList<Paciente> Pacientes => _pacientes;

    public PacienteRepositoryFake Com(Guid pacienteId)
    {
        _ids.Add(pacienteId);
        return this;
    }

    public PacienteRepositoryFake Com(Paciente paciente)
    {
        _pacientes.Add(paciente);
        return Com(paciente.Id);
    }

    public Task<bool> Existe(Guid id) => Task.FromResult(_ids.Contains(id));

    public Task<Paciente?> ObterPorId(Guid id) => Task.FromResult(_pacientes.FirstOrDefault(paciente => paciente.Id == id));

    public Task<Guid?> IdDoCpf(Cpf cpf) =>
        Task.FromResult(_pacientes.Find(paciente => paciente.Cpf == cpf)?.Id);

    public Task Adicionar(Paciente paciente)
    {
        Com(paciente);
        return Task.CompletedTask;
    }

    public Task Atualizar(Paciente paciente)
    {
        Atualizacoes++;
        return Task.CompletedTask;
    }
}
