using MedFacil.Domain.Consultas.Eventos;
using MedFacil.Domain.Lembretes;
using MedFacil.Domain.Lembretes.Observers;
using MedFacil.Domain.Lembretes.Situacoes;
using MedFacil.Domain.Tests.Fakes;

namespace MedFacil.Domain.Tests.Lembretes.Observers;

public class LembreteObserversTests
{
    private static readonly DateTime SegundaAsNove = new(2026, 12, 7, 9, 0, 0);

    private readonly Guid _consultaId = Guid.NewGuid();

    private readonly LembreteRepositoryFake _lembretes = new();

    [Fact]
    public async Task CA01_ConsultaAgendadaProgramaLembrete()
    {
        var handler = new ProgramarLembreteAoAgendarConcreteObserver(_lembretes, RelogioDeTeste.NaSextaAsOito());

        await handler.Tratar(new ConsultaAgendada(_consultaId, SegundaAsNove));

        var lembrete = Assert.Single(_lembretes.Lembretes);
        Assert.Equal(_consultaId, lembrete.ConsultaId);
        Assert.Equal(SegundaAsNove.AddHours(-24), lembrete.EnviarEm);
        Assert.Same(SituacoesLembrete.Pendente, lembrete.Situacao);
    }

    [Fact]
    public async Task CA03_ConsultaRemarcadaCancelaOPendenteEProgramaOutro()
    {
        var anterior = Pendente();
        var novoInicio = SegundaAsNove.AddDays(2);
        var handler = new ReprogramarLembreteAoRemarcarConcreteObserver(_lembretes, RelogioDeTeste.NaSextaAsOito());

        await handler.Tratar(new ConsultaRemarcada(_consultaId, novoInicio));

        Assert.Same(SituacoesLembrete.Cancelado, anterior.Situacao);
        var novo = Assert.Single(_lembretes.Lembretes, lembrete => lembrete != anterior);
        Assert.Equal(novoInicio.AddHours(-24), novo.EnviarEm);
        Assert.Same(SituacoesLembrete.Pendente, novo.Situacao);
    }

    [Fact]
    public async Task CA04_ConsultaCanceladaCancelaOPendente()
    {
        var pendente = Pendente();

        await new CancelarLembreteAoCancelarConcreteObserver(_lembretes).Tratar(new ConsultaCancelada(_consultaId));

        Assert.Same(SituacoesLembrete.Cancelado, pendente.Situacao);
        Assert.Equal(1, _lembretes.Atualizacoes);
    }

    [Fact]
    public async Task CA05_FaltaRegistradaCancelaOPendente()
    {
        var pendente = Pendente();

        await new CancelarLembreteAoRegistrarFaltaConcreteObserver(_lembretes).Tratar(new FaltaRegistrada(_consultaId, Guid.NewGuid()));

        Assert.Same(SituacoesLembrete.Cancelado, pendente.Situacao);
        Assert.Equal(1, _lembretes.Atualizacoes);
    }

    [Fact]
    public async Task SemLembretePendenteNaoFazNada()
    {
        var enviado = Pendente();
        enviado.MarcarEnviado(SegundaAsNove.AddHours(-24));

        await new CancelarLembreteAoCancelarConcreteObserver(_lembretes).Tratar(new ConsultaCancelada(_consultaId));

        Assert.Same(SituacoesLembrete.Enviado, enviado.Situacao);
        Assert.Equal(0, _lembretes.Atualizacoes);
    }

    private Lembrete Pendente()
    {
        var lembrete = Lembrete.Programar(new ProgramacaoLembrete
        {
            ConsultaId = _consultaId,
            InicioConsulta = SegundaAsNove,
            Agora = RelogioDeTeste.SextaAsOito,
        });
        _lembretes.Com(lembrete);
        return lembrete;
    }
}
