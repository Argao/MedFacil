using MedFacil.Domain.Common.Eventos;
using MedFacil.Domain.Consultas;
using MedFacil.Domain.Consultas.Eventos;
using MedFacil.Domain.Tests.Fakes;

namespace MedFacil.Domain.Tests.Consultas;

public class ConsultaEventosTests
{
    private static readonly DateTime SegundaAsNove = ConsultaBuilder.SegundaAsNove;

    private static readonly PeriodoConsulta TercaAsDez = PeriodoConsulta.Criar(new DateTime(2026, 12, 8, 10, 0, 0), TimeSpan.FromMinutes(30));

    [Fact]
    public void AgendarPrimeiraConsultaRegistraConsultaAgendada()
    {
        var consulta = new ConsultaBuilder().Criar();

        Assert.Equal(new ConsultaAgendada(consulta.Id, SegundaAsNove), Assert.Single(consulta.Eventos));
    }

    [Fact]
    public void AgendarRetornoRegistraConsultaAgendada()
    {
        var origem = new ConsultaBuilder().Realizada().Criar();
        var inicio = SegundaAsNove.AddDays(7);

        var retorno = new ConsultaBuilder().RetornoDe(origem).ComInicio(inicio).Criar();

        Assert.Equal(new ConsultaAgendada(retorno.Id, inicio), Assert.Single(retorno.Eventos));
    }

    [Fact]
    public void RemarcarComAntecedenciaRegistraConsultaRemarcada()
    {
        var consulta = SemEventos(new ConsultaBuilder().Criar());

        consulta.Remarcar(TercaAsDez, SegundaAsNove.AddHours(-48));

        Assert.Equal(new ConsultaRemarcada(consulta.Id, TercaAsDez.Inicio), Assert.Single(consulta.Eventos));
    }

    [Fact]
    public void CancelarComAntecedenciaRegistraConsultaCancelada()
    {
        var consulta = SemEventos(new ConsultaBuilder().Criar());

        consulta.Cancelar(SegundaAsNove.AddHours(-48));

        Assert.Equal(new ConsultaCancelada(consulta.Id), Assert.Single(consulta.Eventos));
    }

    [Fact]
    public void CancelarTardioRegistraFaltaRegistrada()
    {
        var consulta = SemEventos(new ConsultaBuilder().Criar());

        consulta.Cancelar(SegundaAsNove.AddHours(-10));

        Assert.Equal(new FaltaRegistrada(consulta.Id, consulta.PacienteId), Assert.Single(consulta.Eventos));
    }

    [Fact]
    public void RemarcarTardioRegistraFaltaRegistradaENaoRemarcada()
    {
        var consulta = SemEventos(new ConsultaBuilder().Criar());

        consulta.Remarcar(TercaAsDez, SegundaAsNove.AddHours(-10));

        Assert.Equal(new FaltaRegistrada(consulta.Id, consulta.PacienteId), Assert.Single(consulta.Eventos));
    }

    [Fact]
    public void RegistrarFaltaRegistraFaltaRegistrada()
    {
        var consulta = SemEventos(new ConsultaBuilder().Criar());

        consulta.RegistrarFalta();

        Assert.Equal(new FaltaRegistrada(consulta.Id, consulta.PacienteId), Assert.Single(consulta.Eventos));
    }

    [Fact]
    public void ConfirmarNaoRegistraEvento()
    {
        var consulta = SemEventos(new ConsultaBuilder().Criar());

        consulta.Confirmar();

        Assert.Empty(consulta.Eventos);
    }

    [Fact]
    public void RetirarEventosDevolveELimpa()
    {
        var consulta = new ConsultaBuilder().Criar();

        IReadOnlyCollection<IDomainEvent> retirados = consulta.RetirarEventos();

        Assert.Single(retirados);
        Assert.Empty(consulta.Eventos);
    }

    private static Consulta SemEventos(Consulta consulta)
    {
        consulta.RetirarEventos();
        return consulta;
    }
}
