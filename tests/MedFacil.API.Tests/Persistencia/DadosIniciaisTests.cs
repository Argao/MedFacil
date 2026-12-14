using MedFacil.Domain.Consultas;
using MedFacil.Domain.Medicos;
using MedFacil.Infrastructure.Persistence;
using MedFacil.Infrastructure.Repositories;

namespace MedFacil.API.Tests.Persistencia;

public sealed class DadosIniciaisTests : IDisposable
{
    private readonly BancoEmMemoria _banco = new();

    [Theory]
    [InlineData("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa")]
    [InlineData("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb")]
    [InlineData("cccccccc-cccc-cccc-cccc-cccccccccccc")]
    public async Task PacienteDosDadosIniciaisExiste(string pacienteId)
    {
        using var contexto = _banco.NovoContexto();

        Assert.True(await new PacienteRepository(contexto).Existe(Guid.Parse(pacienteId)));
    }

    [Fact]
    public async Task PacienteInexistenteNaoExiste()
    {
        using var contexto = _banco.NovoContexto();

        Assert.False(await new PacienteRepository(contexto).Existe(Guid.NewGuid()));
    }

    [Fact]
    public async Task MedicoEhRecarregadoComHorariosDeAtendimento()
    {
        using var contexto = _banco.NovoContexto();

        var medico = await new MedicoRepository(contexto).ObterPorId(DadosIniciais.AnaSouzaId);

        Assert.NotNull(medico);
        Assert.Equal(TimeSpan.FromMinutes(30), medico.DuracaoConsulta);
        Assert.Equal(10, medico.HorariosAtendimento.Count);
        medico.GarantirQueAtendeNo(medico.PeriodoComecandoEm(new DateTime(2026, 12, 7, 9, 0, 0)));
        Assert.Throws<ForaDoHorarioAtendimentoException>(
            () => medico.GarantirQueAtendeNo(PeriodoConsulta.Criar(new DateTime(2026, 12, 7, 13, 0, 0), medico.DuracaoConsulta)));
    }

    public void Dispose() => _banco.Dispose();
}
