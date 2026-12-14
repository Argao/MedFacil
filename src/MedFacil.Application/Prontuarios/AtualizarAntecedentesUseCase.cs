using MedFacil.Domain.Common;
using MedFacil.Domain.Prontuarios;

namespace MedFacil.Application.Prontuarios;

public sealed class AtualizarAntecedentesUseCase(IProntuarioRepository prontuarios, TimeProvider relogio)
{
    public async Task<ProntuarioOutput> Executar(AtualizarAntecedentesInput entrada)
    {
        var agora = relogio.AgoraLocal();
        var existente = await prontuarios.ObterDoPaciente(entrada.PacienteId);
        var prontuario = existente ?? Prontuario.Abrir(entrada.PacienteId, agora);
        prontuario.AtualizarAntecedentes(entrada.Antecedentes.ParaAntecedentes(), agora);
        await (existente is null ? prontuarios.Adicionar(prontuario) : prontuarios.Atualizar(prontuario));
        return ProntuarioOutput.De(prontuario);
    }
}
