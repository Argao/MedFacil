using MedFacil.Domain.Prontuarios;

namespace MedFacil.Application.Prontuarios;

public sealed class ObterProntuarioUseCase(IProntuarioRepository prontuarios)
{
    public async Task<ProntuarioOutput> Executar(Guid pacienteId) =>
        await prontuarios.ObterDoPaciente(pacienteId) is { } prontuario
            ? ProntuarioOutput.De(prontuario)
            : ProntuarioOutput.Vazio(pacienteId);
}
