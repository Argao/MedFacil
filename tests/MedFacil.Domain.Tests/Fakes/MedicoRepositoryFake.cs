using MedFacil.Domain.Medicos;

namespace MedFacil.Domain.Tests.Fakes;

public sealed class MedicoRepositoryFake : IMedicoRepository
{
    private readonly List<Medico> _medicos = [];

    public int Atualizacoes { get; private set; }

    public MedicoRepositoryFake Com(Medico medico)
    {
        _medicos.Add(medico);
        return this;
    }

    public Task<Medico?> ObterPorId(Guid id) => Task.FromResult(_medicos.FirstOrDefault(medico => medico.Id == id));

    public Task Adicionar(Medico medico)
    {
        Com(medico);
        return Task.CompletedTask;
    }

    public Task Atualizar(Medico medico)
    {
        Atualizacoes++;
        return Task.CompletedTask;
    }
}
