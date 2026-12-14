namespace MedFacil.Application.Prontuarios;

public sealed class ListarAcessosUseCase(IRegistroAcessoQuery acessos)
{
    public Task<IReadOnlyList<AcessoProntuarioOutput>> Executar(Guid pacienteId) => acessos.DoPaciente(pacienteId);
}
