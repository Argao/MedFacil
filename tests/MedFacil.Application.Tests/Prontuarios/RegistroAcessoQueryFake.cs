using MedFacil.Application.Prontuarios;

namespace MedFacil.Application.Tests.Prontuarios;

public sealed class RegistroAcessoQueryFake(Guid pacienteId, AcessoProntuarioOutput acesso) : IRegistroAcessoQuery
{
    public Task<IReadOnlyList<AcessoProntuarioOutput>> DoPaciente(Guid id) =>
        Task.FromResult<IReadOnlyList<AcessoProntuarioOutput>>(id == pacienteId ? [acesso] : []);
}
