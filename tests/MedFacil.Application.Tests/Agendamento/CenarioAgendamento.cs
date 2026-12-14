using MedFacil.Domain.Consultas.Factories;
using MedFacil.Domain.Consultas.Services;
using MedFacil.Domain.Medicos;
using MedFacil.Domain.Tests.Fakes;
using Microsoft.Extensions.Time.Testing;

namespace MedFacil.Application.Tests.Agendamento;

public sealed class CenarioAgendamento
{
    public Guid PacienteId { get; } = Guid.NewGuid();

    public Medico Medico { get; } = MedicoDeTeste.ComExpedientePadrao();

    public ConsultaRepositoryFake Consultas { get; } = new();

    public FakeTimeProvider Relogio { get; } = RelogioDeTeste.NaSextaAsOito();

    public DisponibilidadeAgendaService Disponibilidade => new(new MedicoRepositoryFake().Com(Medico), Consultas);

    public AgendamentoService Agendamento => new(Disponibilidade, Factories);

    public RemarcacaoService Remarcacao => new(Disponibilidade, Relogio);

    public ConsultaBuilder ConsultaDoMedico() => new ConsultaBuilder().DoMedico(Medico.Id).DoPaciente(PacienteId);

    private ConsultaFactoryResolver Factories => new(
    [
        new PrimeiraConsultaFactoryConcreteCreator(Relogio, new PacienteRepositoryFake().Com(PacienteId)),
        new RetornoFactoryConcreteCreator(Relogio, Consultas),
    ]);
}
