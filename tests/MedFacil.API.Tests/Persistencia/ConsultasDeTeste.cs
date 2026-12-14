using MedFacil.Domain.Consultas;
using MedFacil.Domain.Consultas.Factories;
using MedFacil.Infrastructure.Persistence;
using MedFacil.Infrastructure.Repositories;
using Microsoft.Extensions.Time.Testing;

namespace MedFacil.API.Tests.Persistencia;

public static class ConsultasDeTeste
{
    public static readonly DateTime SegundaAsNove = new(2026, 12, 7, 9, 0, 0);

    public static Task<Consulta> PrimeiraConsultaDaCarla(MedFacilDbContext contexto, Guid medicoId) =>
        PrimeiraConsulta(contexto, new DadosAgendamento
        {
            PacienteId = DadosIniciais.CarlaMendesId,
            MedicoId = medicoId,
            Inicio = SegundaAsNove,
            Tipo = TipoConsulta.PrimeiraConsulta,
        });

    public static Task<Consulta> PrimeiraConsulta(MedFacilDbContext contexto, DadosAgendamento dados)
    {
        var relogio = new FakeTimeProvider(new DateTimeOffset(dados.Inicio.AddDays(-3), TimeSpan.Zero));
        var factory = new PrimeiraConsultaFactoryConcreteCreator(relogio, new PacienteRepository(contexto));
        return factory.Criar(dados, PeriodoConsulta.Criar(dados.Inicio, TimeSpan.FromMinutes(30)));
    }
}
