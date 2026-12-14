using MedFacil.Domain.Prontuarios;

namespace MedFacil.Domain.Tests.Fakes;

public sealed class ProntuarioRepositoryFake : IProntuarioRepository
{
    private readonly List<Prontuario> _prontuarios = [];

    public int Adicoes { get; private set; }

    public int Atualizacoes { get; private set; }

    public IReadOnlyList<Prontuario> Prontuarios => _prontuarios;

    public ProntuarioRepositoryFake Com(Prontuario prontuario)
    {
        _prontuarios.Add(prontuario);
        return this;
    }

    public Task<Prontuario?> ObterDoPaciente(Guid pacienteId) =>
        Task.FromResult(_prontuarios.Find(prontuario => prontuario.PacienteId == pacienteId));

    public Task<Prontuario?> ObterPelaConsulta(Guid consultaId) =>
        Task.FromResult(_prontuarios.Find(prontuario => prontuario.Atendimentos.Any(atendimento => atendimento.ConsultaId == consultaId)));

    public Task Adicionar(Prontuario prontuario)
    {
        Adicoes++;
        return Task.FromResult(Com(prontuario));
    }

    public Task Atualizar(Prontuario prontuario)
    {
        Atualizacoes++;
        return Task.CompletedTask;
    }

    public Task Excluir(Prontuario prontuario)
    {
        _prontuarios.Remove(prontuario);
        return Task.CompletedTask;
    }
}
