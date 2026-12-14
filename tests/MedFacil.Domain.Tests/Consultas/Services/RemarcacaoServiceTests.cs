using MedFacil.Domain.Consultas;
using MedFacil.Domain.Consultas.Services;
using MedFacil.Domain.Consultas.Situacoes;
using MedFacil.Domain.Medicos;
using MedFacil.Domain.Tests.Fakes;

namespace MedFacil.Domain.Tests.Consultas.Services;

public class RemarcacaoServiceTests
{
    private static readonly DateTime TercaAsDez = new(2026, 12, 8, 10, 0, 0);

    private readonly Medico _medico = MedicoDeTeste.ComExpedientePadrao();

    private readonly ConsultaRepositoryFake _consultas = new();

    private readonly DisponibilidadeAgendaService _disponibilidade;

    public RemarcacaoServiceTests() =>
        _disponibilidade = new DisponibilidadeAgendaService(new MedicoRepositoryFake().Com(_medico), _consultas);

    [Fact]
    public async Task CA08_RemarcarParaHorarioLivreVoltaAAgendada()
    {
        var consulta = ConsultaDoMedico().Confirmada().Criar();
        _consultas.Com(consulta);

        await Remarcacao(RelogioDeTeste.NaSextaAsOito()).Remarcar(consulta, TercaAsDez);

        Assert.Same(SituacoesConsulta.Agendada, consulta.Situacao);
        Assert.Equal(TercaAsDez, consulta.Periodo.Inicio);
    }

    [Fact]
    public async Task CA15_RemarcarCom10HorasPassaAFalta()
    {
        var consulta = ConsultaDoMedico().Confirmada().Criar();
        _consultas.Com(consulta);

        await Remarcacao(RelogioDeTeste.Em(ConsultaBuilder.SegundaAsNove.AddHours(-10))).Remarcar(consulta, TercaAsDez);

        Assert.Same(SituacoesConsulta.Falta, consulta.Situacao);
        Assert.Equal(ConsultaBuilder.SegundaAsNove, consulta.Periodo.Inicio);
    }

    [Fact]
    public async Task CA02_RemarcarParaHorarioOcupadoEhRecusado()
    {
        var consulta = ConsultaDoMedico().Criar();
        _consultas.Com(consulta).Com(ConsultaDoMedico().ComInicio(TercaAsDez).Criar());

        await Assert.ThrowsAsync<HorarioIndisponivelException>(
            () => Remarcacao(RelogioDeTeste.NaSextaAsOito()).Remarcar(consulta, TercaAsDez));
        Assert.Equal(ConsultaBuilder.SegundaAsNove, consulta.Periodo.Inicio);
    }

    private ConsultaBuilder ConsultaDoMedico() => new ConsultaBuilder().DoMedico(_medico.Id);

    private RemarcacaoService Remarcacao(TimeProvider relogio) => new(_disponibilidade, relogio);
}
