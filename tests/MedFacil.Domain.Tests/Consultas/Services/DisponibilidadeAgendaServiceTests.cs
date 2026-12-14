using MedFacil.Domain.Common;
using MedFacil.Domain.Consultas;
using MedFacil.Domain.Consultas.Services;
using MedFacil.Domain.Medicos;
using MedFacil.Domain.Tests.Fakes;

namespace MedFacil.Domain.Tests.Consultas.Services;

public class DisponibilidadeAgendaServiceTests
{
    private static readonly DateTime SegundaAsNove = ConsultaBuilder.SegundaAsNove;

    private readonly Medico _medico = MedicoDeTeste.ComExpedientePadrao();

    private readonly ConsultaRepositoryFake _consultas = new();

    private readonly DisponibilidadeAgendaService _disponibilidade;

    public DisponibilidadeAgendaServiceTests() =>
        _disponibilidade = new DisponibilidadeAgendaService(new MedicoRepositoryFake().Com(_medico), _consultas);

    [Fact]
    public async Task CA02_HorarioComConsultaDas9hAs9h30RecusaAgendamentoAs9h15()
    {
        _consultas.Com(new ConsultaBuilder().DoMedico(_medico.Id).Criar());

        await Assert.ThrowsAsync<HorarioIndisponivelException>(
            () => _disponibilidade.ObterPeriodoDisponivel(Horario(SegundaAsNove.AddMinutes(15))));
    }

    [Fact]
    public async Task RN01_ConsultaDeOutroMedicoNaoConflita()
    {
        _consultas.Com(new ConsultaBuilder().Criar());

        var periodo = await _disponibilidade.ObterPeriodoDisponivel(Horario(SegundaAsNove));

        Assert.Equal(SegundaAsNove, periodo.Inicio);
    }

    [Fact]
    public async Task CA03_HorarioForaDoExpedienteEhRecusado()
    {
        await Assert.ThrowsAsync<ForaDoHorarioAtendimentoException>(
            () => _disponibilidade.ObterPeriodoDisponivel(Horario(SegundaAsNove.AddHours(4))));
    }

    [Fact]
    public async Task CA16_HorarioDeConsultaCanceladaEstaDisponivel()
    {
        _consultas.Com(new ConsultaBuilder().DoMedico(_medico.Id).Cancelada().Criar());

        var periodo = await _disponibilidade.ObterPeriodoDisponivel(Horario(SegundaAsNove));

        Assert.Equal(SegundaAsNove, periodo.Inicio);
    }

    [Fact]
    public async Task RN01_ConsultaRemarcadaNaoConflitaConsigoMesma()
    {
        var consulta = new ConsultaBuilder().DoMedico(_medico.Id).Criar();
        _consultas.Com(consulta);
        var horario = Horario(SegundaAsNove.AddMinutes(15)) with { ConsultaRemarcadaId = consulta.Id };

        var periodo = await _disponibilidade.ObterPeriodoDisponivel(horario);

        Assert.Equal(SegundaAsNove.AddMinutes(15), periodo.Inicio);
    }

    [Fact]
    public async Task MedicoInexistenteLancaEntidadeNaoEncontrada()
    {
        var horario = Horario(SegundaAsNove) with { MedicoId = Guid.NewGuid() };

        await Assert.ThrowsAsync<EntidadeNaoEncontradaException>(() => _disponibilidade.ObterPeriodoDisponivel(horario));
    }

    [Fact]
    public async Task PeriodoDevolvidoTemADuracaoDoMedico()
    {
        var periodo = await _disponibilidade.ObterPeriodoDisponivel(Horario(SegundaAsNove));

        Assert.Equal(_medico.DuracaoConsulta, periodo.Fim - periodo.Inicio);
    }

    private HorarioSolicitado Horario(DateTime inicio) => new() { MedicoId = _medico.Id, Inicio = inicio };
}
