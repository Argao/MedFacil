using MedFacil.Domain.Convenios;

namespace MedFacil.Domain.Tests.Fakes;

public sealed class ConvenioRepositoryFake : IConvenioRepository
{
    private readonly List<Convenio> _convenios = [];

    public int Atualizacoes { get; private set; }

    public ConvenioRepositoryFake Com(Convenio convenio)
    {
        _convenios.Add(convenio);
        return this;
    }

    public Task<Convenio?> ObterPorId(Guid id) => Task.FromResult(_convenios.FirstOrDefault(convenio => convenio.Id == id));

    public Task<IReadOnlyList<Convenio>> Listar() => Task.FromResult<IReadOnlyList<Convenio>>(_convenios.ToList());

    public Task Adicionar(Convenio convenio)
    {
        Com(convenio);
        return Task.CompletedTask;
    }

    public Task Atualizar(Convenio convenio)
    {
        Atualizacoes++;
        return Task.CompletedTask;
    }
}
