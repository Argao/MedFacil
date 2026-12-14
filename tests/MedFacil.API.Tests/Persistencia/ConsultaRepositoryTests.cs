using MedFacil.Domain.Consultas;
using MedFacil.Domain.Consultas.Factories;
using MedFacil.Domain.Consultas.Situacoes;
using MedFacil.Infrastructure.Persistence;
using MedFacil.Infrastructure.Repositories;
using Microsoft.Extensions.Time.Testing;

namespace MedFacil.API.Tests.Persistencia;

public sealed class ConsultaRepositoryTests : IDisposable
{
    private static readonly DateTime SegundaAsNove = new(2026, 12, 7, 9, 0, 0);

    private readonly BancoEmMemoria _banco = new();

    [Fact]
    public async Task ConsultaSalvaEhRecarregadaComSituacaoPeriodoETipo()
    {
        var consulta = await Salvar(SegundaAsNove);

        var recarregada = await Recarregar(consulta.Id);

        Assert.Equal(consulta.Periodo, recarregada.Periodo);
        Assert.Equal(TipoConsulta.PrimeiraConsulta, recarregada.Tipo);
        Assert.Same(SituacoesConsulta.Agendada, recarregada.Situacao);
        Assert.Equal(DadosIniciais.CarlaMendesId, recarregada.PacienteId);
        Assert.Equal(DadosIniciais.AnaSouzaId, recarregada.MedicoId);
    }

    [Fact]
    public async Task CA07_ConsultaConfirmadaContinuaConfirmadaAposRecarregar()
    {
        var consulta = await Salvar(SegundaAsNove);

        await Alterar(consulta.Id, carregada => carregada.Confirmar());

        Assert.Same(SituacoesConsulta.Confirmada, (await Recarregar(consulta.Id)).Situacao);
    }

    [Fact]
    public async Task PeriodoRemarcadoEhPersistido()
    {
        var consulta = await Salvar(SegundaAsNove);
        var tercaAsDez = PeriodoConsulta.Criar(new DateTime(2026, 12, 8, 10, 0, 0), TimeSpan.FromMinutes(30));

        await Alterar(consulta.Id, carregada => carregada.Remarcar(tercaAsDez, SegundaAsNove.AddDays(-3)));

        Assert.Equal(tercaAsDez, (await Recarregar(consulta.Id)).Periodo);
    }

    [Fact]
    public async Task ListarDoMedicoNoDiaTrazSoConsultasDaqueleMedicoEDia()
    {
        var doDia = await Salvar(SegundaAsNove);
        await Salvar(SegundaAsNove.AddDays(1));
        await Salvar(SegundaAsNove.AddHours(14).AddMinutes(59));

        using var contexto = _banco.NovoContexto();
        var consultas = await new ConsultaRepository(contexto).ListarDoMedicoNoDia(DadosIniciais.AnaSouzaId, new DateOnly(2026, 12, 7));
        var deOutroMedico = await new ConsultaRepository(contexto).ListarDoMedicoNoDia(DadosIniciais.BrunoLimaId, new DateOnly(2026, 12, 7));

        Assert.Equal(2, consultas.Count);
        Assert.Contains(consultas, consulta => consulta.Id == doDia.Id);
        Assert.Empty(deOutroMedico);
    }

    [Fact]
    public async Task ConsultaInexistenteNaoEhEncontrada()
    {
        using var contexto = _banco.NovoContexto();

        Assert.Null(await new ConsultaRepository(contexto).ObterPorId(Guid.NewGuid()));
    }

    public void Dispose() => _banco.Dispose();

    private async Task<Consulta> Salvar(DateTime inicio)
    {
        using var contexto = _banco.NovoContexto();
        var relogio = new FakeTimeProvider(new DateTimeOffset(2026, 12, 4, 8, 0, 0, TimeSpan.Zero));
        var factory = new PrimeiraConsultaFactoryConcreteCreator(relogio, new PacienteRepository(contexto));
        var dados = new DadosAgendamento
        {
            PacienteId = DadosIniciais.CarlaMendesId,
            MedicoId = DadosIniciais.AnaSouzaId,
            Inicio = inicio,
            Tipo = TipoConsulta.PrimeiraConsulta,
        };
        var consulta = await factory.Criar(dados, PeriodoConsulta.Criar(inicio, TimeSpan.FromMinutes(30)));
        await new ConsultaRepository(contexto).Adicionar(consulta);
        return consulta;
    }

    private async Task Alterar(Guid consultaId, Action<Consulta> alteracao)
    {
        using var contexto = _banco.NovoContexto();
        var repositorio = new ConsultaRepository(contexto);
        var consulta = await repositorio.ObterPorId(consultaId);
        alteracao(consulta!);
        await repositorio.Atualizar(consulta!);
    }

    private async Task<Consulta> Recarregar(Guid consultaId)
    {
        using var contexto = _banco.NovoContexto();
        return (await new ConsultaRepository(contexto).ObterPorId(consultaId))!;
    }
}
