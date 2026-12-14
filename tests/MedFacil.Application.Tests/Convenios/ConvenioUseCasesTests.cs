using MedFacil.Application.Convenios;
using MedFacil.Domain.Common;
using MedFacil.Domain.Convenios;
using MedFacil.Domain.Tests.Fakes;

namespace MedFacil.Application.Tests.Convenios;

public class ConvenioUseCasesTests
{
    private readonly ConvenioRepositoryFake _convenios = new();

    [Fact]
    public async Task CA18_ConvenioCadastradoFicaAtivo()
    {
        var saida = await new CadastrarConvenioUseCase(_convenios).Executar(new ConvenioInput("Bem Estar", 140m));

        Assert.True(saida.Ativo);
        Assert.Equal(140m, saida.ValorConsulta);
        Assert.True((await _convenios.ObterPorId(saida.Id))!.Ativo);
    }

    [Fact]
    public async Task CA19_DesativarSalvaInativo()
    {
        var convenio = Convenio.Cadastrar("Saúde Mais", Dinheiro.Criar(150m));
        _convenios.Com(convenio);

        var saida = await new DesativarConvenioUseCase(_convenios).Executar(convenio.Id);

        Assert.False(saida.Ativo);
        Assert.False(convenio.Ativo);
        Assert.Equal(1, _convenios.Atualizacoes);
    }

    [Fact]
    public async Task DesativarConvenioInexistenteEhRecusado() =>
        await Assert.ThrowsAsync<EntidadeNaoEncontradaException>(() =>
            new DesativarConvenioUseCase(_convenios).Executar(Guid.NewGuid()));

    [Fact]
    public async Task ListarDevolveAtivosEInativos()
    {
        var inativo = Convenio.Cadastrar("Vida Plena", Dinheiro.Criar(120m));
        inativo.Desativar();
        _convenios.Com(Convenio.Cadastrar("Saúde Mais", Dinheiro.Criar(150m))).Com(inativo);

        var convenios = await new ListarConveniosUseCase(_convenios).Executar();

        Assert.Equal([true, false], convenios.Select(convenio => convenio.Ativo));
    }
}
