namespace MedFacil.Domain.Pacientes;

public interface IPacienteRepository
{
    Task<bool> Existe(Guid id);

    Task<Paciente?> ObterPorId(Guid id);

    Task<Guid?> IdDoCpf(Cpf cpf);

    Task Adicionar(Paciente paciente);

    Task Atualizar(Paciente paciente);
}
