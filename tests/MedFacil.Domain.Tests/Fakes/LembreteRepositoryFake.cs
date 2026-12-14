using MedFacil.Domain.Lembretes;
using MedFacil.Domain.Lembretes.Situacoes;

namespace MedFacil.Domain.Tests.Fakes;

public sealed class LembreteRepositoryFake : ILembreteRepository
{
    private readonly List<Lembrete> _lembretes = [];

    public IReadOnlyList<Lembrete> Lembretes => _lembretes;

    public int Atualizacoes { get; private set; }

    public LembreteRepositoryFake Com(Lembrete lembrete)
    {
        _lembretes.Add(lembrete);
        return this;
    }

    public Task Adicionar(Lembrete lembrete)
    {
        _lembretes.Add(lembrete);
        return Task.CompletedTask;
    }

    public Task Atualizar(Lembrete lembrete)
    {
        Atualizacoes++;
        return Task.CompletedTask;
    }

    public Task<Lembrete?> ObterPendenteDaConsulta(Guid consultaId) =>
        Task.FromResult(_lembretes.FirstOrDefault(lembrete => lembrete.ConsultaId == consultaId && EhPendente(lembrete)));

    public Task<IReadOnlyList<Lembrete>> ListarPendentesAte(DateTime agora)
    {
        var vencidos = _lembretes.Where(lembrete => EhPendente(lembrete) && lembrete.EnviarEm <= agora);
        return Task.FromResult<IReadOnlyList<Lembrete>>(vencidos.ToList());
    }

    private static bool EhPendente(Lembrete lembrete) => lembrete.Situacao == SituacoesLembrete.Pendente;
}
