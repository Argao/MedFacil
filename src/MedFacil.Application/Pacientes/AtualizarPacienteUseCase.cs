using MedFacil.Domain.Pacientes;
using MedFacil.Domain.Pacientes.Services;

namespace MedFacil.Application.Pacientes;

public sealed class AtualizarPacienteUseCase(ICadastroPacienteService cadastro, IPacienteRepository pacientes)
{
    public async Task<PacienteOutput> Executar(AtualizarPacienteInput input)
    {
        var paciente = await cadastro.Atualizar(new AtualizacaoPaciente(input.Id, input.Dados.ParaDados()));
        await pacientes.Atualizar(paciente);
        return PacienteOutput.De(paciente);
    }
}
