using MedFacil.Application.Medicos;
using MedFacil.Domain.Common;
using MedFacil.Domain.Medicos;
using MedFacil.Domain.Tests.Fakes;

namespace MedFacil.Application.Tests.Medicos;

public class CadastroMedicoUseCasesTests
{
    private readonly MedicoRepositoryFake _medicos = new();

    [Fact]
    public async Task CA16_CadastraComHorariosEDuracaoDeVinteMinutos()
    {
        var saida = await new CadastrarMedicoUseCase(_medicos).Executar(EntradasDeTeste.Medico());

        var medico = (await _medicos.ObterPorId(saida.Id))!;
        Assert.Equal(TimeSpan.FromMinutes(20), medico.DuracaoConsulta);
        Assert.Equal(12, medico.IniciosPossiveisNo(new DateOnly(2026, 12, 7)).Count());
        Assert.Equal(20, saida.DuracaoConsultaMinutos);
        Assert.Equal([new HorarioAtendimentoOutput { DiaSemana = DayOfWeek.Monday, Inicio = new TimeOnly(8, 0), Fim = new TimeOnly(12, 0) }], saida.Horarios);
    }

    [Fact]
    public async Task CA17_SemHorarioNaoCadastra()
    {
        await Assert.ThrowsAsync<MedicoInvalidoException>(() =>
            new CadastrarMedicoUseCase(_medicos).Executar(EntradasDeTeste.Medico() with { Horarios = [] }));
        Assert.Null(await _medicos.ObterPorId(Guid.Empty));
    }

    [Fact]
    public async Task ValorNegativoNaoCadastra() =>
        await Assert.ThrowsAsync<ValorNegativoException>(() =>
            new CadastrarMedicoUseCase(_medicos).Executar(EntradasDeTeste.Medico() with { ValorConsulta = -1m }));

    [Fact]
    public async Task AtualizarTrocaValorESalva()
    {
        var medico = MedicoDeTeste.ComExpedientePadrao();
        _medicos.Com(medico);

        var saida = await new AtualizarMedicoUseCase(_medicos)
            .Executar(new AtualizarMedicoInput(medico.Id, EntradasDeTeste.Medico() with { ValorConsulta = 320m }));

        Assert.Equal(320m, saida.ValorConsulta);
        Assert.Equal(Dinheiro.Criar(320m), medico.ValorConsulta);
        Assert.Equal(1, _medicos.Atualizacoes);
    }

    [Fact]
    public async Task AtualizarMedicoInexistenteEhRecusado() =>
        await Assert.ThrowsAsync<EntidadeNaoEncontradaException>(() =>
            new AtualizarMedicoUseCase(_medicos).Executar(new AtualizarMedicoInput(Guid.NewGuid(), EntradasDeTeste.Medico())));
}
