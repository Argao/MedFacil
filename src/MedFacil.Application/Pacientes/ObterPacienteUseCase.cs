using MedFacil.Domain.Common;

namespace MedFacil.Application.Pacientes;

public sealed class ObterPacienteUseCase(IPacienteQuery pacientes)
{
    public async Task<PacienteOutput> Executar(Guid id) =>
        await pacientes.Obter(id) ?? throw new EntidadeNaoEncontradaException("Paciente", id);
}
