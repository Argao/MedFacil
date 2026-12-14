using MedFacil.Domain.Cobrancas;
using MedFacil.Domain.Common;
using MedFacil.Domain.Consultas;
using MedFacil.Domain.Pagamentos;
using MedFacil.Infrastructure.Persistence;
using MedFacil.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace MedFacil.API.Tests.Persistencia;

public sealed class CobrancaPersistenciaTests : IDisposable
{
    private static readonly DateTime SegundaAsNove = new(2026, 12, 7, 9, 0, 0);

    private static readonly Cobranca Particular = new(Dinheiro.Criar(300m), RegraCobranca.Particular);

    private readonly BancoEmMemoria _banco = new();

    [Fact]
    public async Task PacienteEhRecarregadoComCarteirinha()
    {
        using var contexto = _banco.NovoContexto();

        var diego = await new PacienteRepository(contexto).ObterPorId(DadosIniciais.DiegoAlvesId);

        Assert.Equal(DadosIniciais.SaudeMaisId, diego!.Carteirinha!.ConvenioId);
        Assert.False(string.IsNullOrWhiteSpace(diego.Carteirinha.Numero));
    }

    [Fact]
    public async Task PacienteSemCarteirinhaEhRecarregadoSemCarteirinha()
    {
        using var contexto = _banco.NovoContexto();

        var carla = await new PacienteRepository(contexto).ObterPorId(DadosIniciais.CarlaMendesId);

        Assert.Null(carla!.Carteirinha);
    }

    [Fact]
    public async Task MedicoEhRecarregadoComValorDeConsulta()
    {
        using var contexto = _banco.NovoContexto();

        var ana = await new MedicoRepository(contexto).ObterPorId(DadosIniciais.AnaSouzaId);

        Assert.Equal(Dinheiro.Criar(300m), ana!.ValorConsulta);
    }

    [Fact]
    public async Task ConveniosDosDadosIniciaisSaoRecarregadosComValorEAtividade()
    {
        using var contexto = _banco.NovoContexto();
        var convenios = new ConvenioRepository(contexto);

        var saudeMais = await convenios.ObterPorId(DadosIniciais.SaudeMaisId);
        var vidaPlena = await convenios.ObterPorId(DadosIniciais.VidaPlenaId);

        Assert.True(saudeMais!.Ativo);
        Assert.Equal(Dinheiro.Criar(150m), saudeMais.ValorConsulta);
        Assert.False(vidaPlena!.Ativo);
    }

    [Fact]
    public async Task PagamentoSalvoEhRecarregadoComValorFormaESituacao()
    {
        var consulta = await SalvarConsulta();
        var pagamento = Pagamento.Registrar(Particular, Dados(consulta.Id, FormaPagamento.Pix));
        await SalvarPagamento(pagamento);

        using var contexto = _banco.NovoContexto();
        var recarregado = await contexto.Pagamentos.SingleAsync(item => item.Id == pagamento.Id);

        Assert.Equal(Dinheiro.Criar(300m), recarregado.Valor);
        Assert.Equal(FormaPagamento.Pix, recarregado.Forma);
        Assert.Equal(SituacaoPagamento.Pago, recarregado.Situacao);
        Assert.Equal(SegundaAsNove, recarregado.RegistradoEm);
        Assert.True(await new PagamentoRepository(contexto).ExisteParaConsulta(consulta.Id));
    }

    [Fact]
    public async Task BancoRecusaDoisPagamentosParaAMesmaConsulta()
    {
        var consulta = await SalvarConsulta();
        await SalvarPagamento(Pagamento.Registrar(Particular, Dados(consulta.Id, FormaPagamento.Pix)));

        await Assert.ThrowsAsync<DbUpdateException>(() =>
            SalvarPagamento(Pagamento.Registrar(Particular, Dados(consulta.Id, FormaPagamento.Dinheiro))));
    }

    public void Dispose() => _banco.Dispose();

    private async Task<Consulta> SalvarConsulta()
    {
        using var contexto = _banco.NovoContexto();
        var consulta = await ConsultasDeTeste.PrimeiraConsultaDaCarla(contexto, DadosIniciais.AnaSouzaId);
        await new ConsultaRepository(contexto).Adicionar(consulta);
        return consulta;
    }

    private async Task SalvarPagamento(Pagamento pagamento)
    {
        using var contexto = _banco.NovoContexto();
        await new PagamentoRepository(contexto).Adicionar(pagamento);
    }

    private static DadosPagamento Dados(Guid consultaId, FormaPagamento forma) => new()
    {
        ConsultaId = consultaId,
        Forma = forma,
        RegistradoEm = SegundaAsNove,
    };
}
