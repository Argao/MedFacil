using MedFacil.Domain.Common;
using MedFacil.Domain.Consultas;
using MedFacil.Domain.Medicos;
using MedFacil.Domain.Tests.Fakes;

namespace MedFacil.Domain.Tests.Medicos;

public class MedicoTests
{
    [Fact]
    public void CA03_PeriodoForaDoHorarioDeAtendimentoEhRecusado()
    {
        var medico = MedicoDeTeste.ComExpedientePadrao();
        var segundaAsTreze = medico.PeriodoComecandoEm(new DateTime(2026, 12, 7, 13, 0, 0));

        Assert.Throws<ForaDoHorarioAtendimentoException>(() => medico.GarantirQueAtendeNo(segundaAsTreze));
    }

    [Fact]
    public void CA03_PeriodoNoFimDeSemanaEhRecusado()
    {
        var medico = MedicoDeTeste.ComExpedientePadrao();
        var domingoAsNove = medico.PeriodoComecandoEm(new DateTime(2026, 12, 6, 9, 0, 0));

        Assert.Throws<ForaDoHorarioAtendimentoException>(() => medico.GarantirQueAtendeNo(domingoAsNove));
    }

    [Theory]
    [InlineData(9)]
    [InlineData(15)]
    public void RN02_PeriodoDentroDeUmaDasFaixasEhAceito(int hora)
    {
        var medico = MedicoDeTeste.ComExpedientePadrao();
        var periodo = medico.PeriodoComecandoEm(new DateTime(2026, 12, 7, hora, 0, 0));

        medico.GarantirQueAtendeNo(periodo);
    }

    [Fact]
    public void CA16_CadastrarComHorariosEDuracao()
    {
        var segunda = HorarioAtendimento.Criar(DayOfWeek.Monday, FaixaHorario.Criar(new TimeOnly(8, 0), new TimeOnly(9, 0)));

        var medico = Medico.Cadastrar(MedicoDeTeste.Dados() with { DuracaoConsulta = TimeSpan.FromMinutes(20), Horarios = [segunda] });

        Assert.Equal("Clínica geral", medico.Especialidade);
        Assert.Equal(Dinheiro.Criar(300m), medico.ValorConsulta);
        Assert.Equal(
            [new DateTime(2026, 12, 7, 8, 0, 0), new DateTime(2026, 12, 7, 8, 20, 0), new DateTime(2026, 12, 7, 8, 40, 0)],
            medico.IniciosPossiveisNo(new DateOnly(2026, 12, 7)));
        Assert.Equal(new DateTime(2026, 12, 7, 8, 20, 0), medico.PeriodoComecandoEm(new DateTime(2026, 12, 7, 8, 0, 0)).Fim);
    }

    [Fact]
    public void CA17_SemHorarioEhRecusado() =>
        Assert.Throws<MedicoInvalidoException>(() => Medico.Cadastrar(MedicoDeTeste.Dados() with { Horarios = [] }));

    [Theory]
    [InlineData(0)]
    [InlineData(-30)]
    public void DuracaoNaoPositivaEhRecusada(int minutos) =>
        Assert.Throws<MedicoInvalidoException>(() =>
            Medico.Cadastrar(MedicoDeTeste.Dados() with { DuracaoConsulta = TimeSpan.FromMinutes(minutos) }));

    [Fact]
    public void NomeVazioEhRecusado() =>
        Assert.Throws<MedicoInvalidoException>(() => Medico.Cadastrar(MedicoDeTeste.Dados() with { Nome = " " }));

    [Fact]
    public void AtualizarTrocaHorariosEValor()
    {
        var medico = MedicoDeTeste.ComExpedientePadrao();
        var sabado = HorarioAtendimento.Criar(DayOfWeek.Saturday, FaixaHorario.Criar(new TimeOnly(8, 0), new TimeOnly(12, 0)));

        medico.Atualizar(MedicoDeTeste.Dados() with { ValorConsulta = Dinheiro.Criar(350m), Horarios = [sabado] });

        Assert.Equal(Dinheiro.Criar(350m), medico.ValorConsulta);
        Assert.Equal([sabado], medico.HorariosAtendimento);
        Assert.Empty(medico.IniciosPossiveisNo(new DateOnly(2026, 12, 7)));
    }

    [Fact]
    public void AtualizarSemHorarioEhRecusadoEMantemOsAnteriores()
    {
        var medico = MedicoDeTeste.ComExpedientePadrao();

        Assert.Throws<MedicoInvalidoException>(() => medico.Atualizar(MedicoDeTeste.Dados() with { Horarios = [] }));
        Assert.Equal(10, medico.HorariosAtendimento.Count);
    }

    [Fact]
    public void IniciosPossiveisNoDiaUsamTodasAsFaixasDoDia()
    {
        var medico = MedicoDeTeste.ComExpedientePadrao();

        var inicios = medico.IniciosPossiveisNo(new DateOnly(2026, 12, 7)).ToList();

        Assert.Equal(16, inicios.Count);
        Assert.Equal(new DateTime(2026, 12, 7, 8, 0, 0), inicios[0]);
        Assert.Equal(new DateTime(2026, 12, 7, 11, 30, 0), inicios[7]);
        Assert.Equal(new DateTime(2026, 12, 7, 14, 0, 0), inicios[8]);
        Assert.Equal(new DateTime(2026, 12, 7, 17, 30, 0), inicios[15]);
    }

    [Fact]
    public void DiaSemAtendimentoNaoTemInicios() =>
        Assert.Empty(MedicoDeTeste.ComExpedientePadrao().IniciosPossiveisNo(new DateOnly(2026, 12, 6)));
}
