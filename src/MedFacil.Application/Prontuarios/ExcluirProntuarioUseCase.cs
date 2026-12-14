using MedFacil.Domain.Common;
using MedFacil.Domain.Prontuarios;

namespace MedFacil.Application.Prontuarios;

public sealed class ExcluirProntuarioUseCase(IProntuarioRepository prontuarios, TimeProvider relogio)
{
    public async Task Executar(Guid pacienteId)
    {
        var prontuario = await prontuarios.ObterDoPaciente(pacienteId)
            ?? throw new EntidadeNaoEncontradaException("Prontuário do paciente", pacienteId);
        prontuario.GarantirQuePodeSerExcluido(relogio.AgoraLocal());
        await prontuarios.Excluir(prontuario);
    }
}
