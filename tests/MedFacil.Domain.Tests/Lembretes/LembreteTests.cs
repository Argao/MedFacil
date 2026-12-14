using MedFacil.Domain.Lembretes;
using MedFacil.Domain.Lembretes.Situacoes;

namespace MedFacil.Domain.Tests.Lembretes;

public class LembreteTests
{
    private static readonly DateTime SextaAsOito = new(2026, 12, 4, 8, 0, 0);

    private static readonly DateTime SegundaAsNove = new(2026, 12, 7, 9, 0, 0);

    private readonly Guid _consultaId = Guid.NewGuid();

    [Fact]
    public void CA01_LembreteProgramadoVinteEQuatroHorasAntes()
    {
        var lembrete = Lembrete.Programar(new ProgramacaoLembrete
        {
            ConsultaId = _consultaId,
            InicioConsulta = SegundaAsNove,
            Agora = SextaAsOito,
        });

        Assert.Equal(_consultaId, lembrete.ConsultaId);
        Assert.Equal(new DateTime(2026, 12, 6, 9, 0, 0), lembrete.EnviarEm);
        Assert.Same(SituacoesLembrete.Pendente, lembrete.Situacao);
        Assert.Null(lembrete.EnviadoEm);
    }

    [Fact]
    public void CA02_ConsultaEmMenosDeVinteEQuatroHorasProgramaParaAgora()
    {
        var segundaAsOito = new DateTime(2026, 12, 7, 8, 0, 0);
        var segundaAsQuinze = new DateTime(2026, 12, 7, 15, 0, 0);

        var lembrete = Lembrete.Programar(new ProgramacaoLembrete
        {
            ConsultaId = _consultaId,
            InicioConsulta = segundaAsQuinze,
            Agora = segundaAsOito,
        });

        Assert.Equal(segundaAsOito, lembrete.EnviarEm);
    }

    [Fact]
    public void MarcarEnviadoGuardaADataDeEnvio()
    {
        var lembrete = Lembrete.Programar(new ProgramacaoLembrete
        {
            ConsultaId = _consultaId,
            InicioConsulta = SegundaAsNove,
            Agora = SextaAsOito,
        });
        var domingoAsNove = new DateTime(2026, 12, 6, 9, 0, 0);

        lembrete.MarcarEnviado(domingoAsNove);

        Assert.Same(SituacoesLembrete.Enviado, lembrete.Situacao);
        Assert.Equal(domingoAsNove, lembrete.EnviadoEm);
    }

    [Fact]
    public void CancelarDeixaCancelado()
    {
        var lembrete = Lembrete.Programar(new ProgramacaoLembrete
        {
            ConsultaId = _consultaId,
            InicioConsulta = SegundaAsNove,
            Agora = SextaAsOito,
        });

        lembrete.Cancelar();

        Assert.Same(SituacoesLembrete.Cancelado, lembrete.Situacao);
    }
}
