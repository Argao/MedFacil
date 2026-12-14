using MedFacil.Domain.Consultas;

namespace MedFacil.Domain.Tests.Fakes;

public sealed class ConsultaRepositoryFake : IConsultaRepository
{
    private readonly List<Consulta> _consultas = [];

    public IReadOnlyList<Consulta> Consultas => _consultas;

    public int Atualizacoes { get; private set; }

    public ConsultaRepositoryFake Com(Consulta consulta)
    {
        _consultas.Add(consulta);
        return this;
    }

    public Task<Consulta?> ObterPorId(Guid id) => Task.FromResult(_consultas.FirstOrDefault(consulta => consulta.Id == id));

    public Task<IReadOnlyList<Consulta>> ListarDoMedicoNoDia(Guid medicoId, DateOnly dia)
    {
        var doDia = _consultas.Where(consulta => consulta.MedicoId == medicoId && consulta.Periodo.Dia == dia);
        return Task.FromResult<IReadOnlyList<Consulta>>(doDia.ToList());
    }

    public Task Adicionar(Consulta consulta)
    {
        _consultas.Add(consulta);
        return Task.CompletedTask;
    }

    public Task Atualizar(Consulta consulta)
    {
        Atualizacoes++;
        return Task.CompletedTask;
    }
}
