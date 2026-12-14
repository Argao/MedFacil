using MedFacil.Domain.Common;
using MedFacil.Domain.Convenios;

namespace MedFacil.Domain.Tests.Convenios;

public class ConvenioTests
{
    [Fact]
    public void CA18_ConvenioCadastradoNasceAtivo()
    {
        var convenio = Convenio.Cadastrar("Saúde Mais", Dinheiro.Criar(150m));

        Assert.True(convenio.Ativo);
        Assert.NotEqual(Guid.Empty, convenio.Id);
        convenio.GarantirQueEstaAtivo();
    }

    [Fact]
    public void CA19_DesativarDeixaInativo()
    {
        var convenio = Convenio.Cadastrar("Vida Plena", Dinheiro.Criar(120m));

        convenio.Desativar();

        Assert.False(convenio.Ativo);
        Assert.Throws<ConvenioInvalidoException>(convenio.GarantirQueEstaAtivo);
    }

    [Fact]
    public void ConvenioSemNomeEhRecusado() =>
        Assert.Throws<ConvenioInvalidoException>(() => Convenio.Cadastrar(" ", Dinheiro.Criar(150m)));

    [Fact]
    public void CarteirinhaComNumeroVazioEhRecusada() =>
        Assert.Throws<ConvenioInvalidoException>(() => Carteirinha.Criar(Guid.NewGuid(), " "));
}
