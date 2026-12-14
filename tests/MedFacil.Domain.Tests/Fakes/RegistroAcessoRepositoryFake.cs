using MedFacil.Domain.Prontuarios.Auditoria;

namespace MedFacil.Domain.Tests.Fakes;

public sealed class RegistroAcessoRepositoryFake : IRegistroAcessoRepository
{
    private readonly List<AcessoProntuario> _acessos = [];

    public IReadOnlyList<AcessoProntuario> Acessos => _acessos;

    public Task Registrar(AcessoProntuario acesso)
    {
        _acessos.Add(acesso);
        return Task.CompletedTask;
    }
}
