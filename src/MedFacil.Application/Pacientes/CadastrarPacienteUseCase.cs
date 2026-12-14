using MedFacil.Domain.Pacientes;
using MedFacil.Domain.Pacientes.Services;

namespace MedFacil.Application.Pacientes;

public sealed class CadastrarPacienteUseCase(ICadastroPacienteService cadastro, IPacienteRepository pacientes)
{
    public async Task<PacienteOutput> Executar(PacienteInput input)
    {
        var paciente = await cadastro.Cadastrar(input.ParaDados());
        await pacientes.Adicionar(paciente);
        return PacienteOutput.De(paciente);
    }
}
