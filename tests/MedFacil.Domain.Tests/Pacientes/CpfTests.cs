using MedFacil.Domain.Pacientes;

namespace MedFacil.Domain.Tests.Pacientes;

public class CpfTests
{
    [Theory]
    [InlineData("52998224725")]
    [InlineData("11144477735")]
    [InlineData("12345678909")]
    public void CpfValidoSemMascaraEhAceito(string numero) => Assert.Equal(numero, Cpf.Criar(numero).Numero);

    [Fact]
    public void CpfValidoComMascaraFicaSoComDigitos() =>
        Assert.Equal("52998224725", Cpf.Criar(" 529.982.247-25 ").Numero);

    [Theory]
    [InlineData("52998224724")]
    [InlineData("52998224715")]
    public void CA10_DigitoVerificadorErradoEhRecusado(string numero) =>
        Assert.Throws<CpfInvalidoException>(() => Cpf.Criar(numero));

    [Theory]
    [InlineData("111.111.111-11")]
    [InlineData("00000000000")]
    public void SequenciaRepetidaEhRecusada(string numero) =>
        Assert.Throws<CpfInvalidoException>(() => Cpf.Criar(numero));

    [Theory]
    [InlineData("5299822472")]
    [InlineData("529982247250")]
    [InlineData("")]
    public void TamanhoErradoEhRecusado(string numero) =>
        Assert.Throws<CpfInvalidoException>(() => Cpf.Criar(numero));

    [Fact]
    public void CpfsComOMesmoNumeroSaoIguais() =>
        Assert.Equal(Cpf.Criar("529.982.247-25"), Cpf.Criar("52998224725"));
}
