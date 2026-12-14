using MedFacil.Domain.Common.Eventos;
using MedFacil.Domain.Consultas.Eventos;
using MedFacil.Infrastructure.Persistence;
using MedFacil.Infrastructure.Persistence.Eventos;
using MedFacil.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace MedFacil.API.Tests.Persistencia;

public sealed class DespachoEventosTests : IDisposable
{
    private readonly BancoEmMemoria _banco = new();

    private readonly ObserverQueRegistraFake _handler;

    private readonly ServiceProvider _servicos;

    public DespachoEventosTests()
    {
        _handler = new ObserverQueRegistraFake(_banco);
        _servicos = new ServiceCollection()
            .AddSingleton<IDomainEventObserver<ConsultaAgendada>>(_handler)
            .BuildServiceProvider();
    }

    [Fact]
    public async Task EventosSaoDespachadosDepoisDeSalvar()
    {
        using var contexto = ContextoComDespacho();
        var consulta = await ConsultasDeTeste.PrimeiraConsultaDaCarla(contexto, DadosIniciais.AnaSouzaId);

        await new ConsultaRepository(contexto).Adicionar(consulta);

        var recebido = Assert.Single(_handler.Recebidos);
        Assert.Equal(new ConsultaAgendada(consulta.Id, ConsultasDeTeste.SegundaAsNove), recebido.Evento);
        Assert.True(recebido.ConsultaJaSalva);
        Assert.Empty(consulta.Eventos);
    }

    [Fact]
    public async Task EventosNaoSaoDespachadosDuasVezes()
    {
        using var contexto = ContextoComDespacho();
        var consulta = await ConsultasDeTeste.PrimeiraConsultaDaCarla(contexto, DadosIniciais.AnaSouzaId);
        await new ConsultaRepository(contexto).Adicionar(consulta);

        await contexto.SaveChangesAsync();

        Assert.Single(_handler.Recebidos);
    }

    [Fact]
    public async Task FalhaAoSalvarNaoDespachaEventos()
    {
        using var contexto = ContextoComDespacho();
        var consultaDeMedicoInexistente = await ConsultasDeTeste.PrimeiraConsultaDaCarla(contexto, Guid.NewGuid());

        await Assert.ThrowsAsync<DbUpdateException>(() => new ConsultaRepository(contexto).Adicionar(consultaDeMedicoInexistente));

        Assert.Empty(_handler.Recebidos);
    }

    public void Dispose()
    {
        _servicos.Dispose();
        _banco.Dispose();
    }

    private MedFacilDbContext ContextoComDespacho() => _banco.NovoContexto(new DomainEventDispatcher(_servicos));
}
