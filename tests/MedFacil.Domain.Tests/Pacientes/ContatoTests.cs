using MedFacil.Domain.Pacientes;

namespace MedFacil.Domain.Tests.Pacientes;

public class ContatoTests
{
    [Fact]
    public void SemTelefoneNemEmailEhRecusado() =>
        Assert.Throws<ContatoInvalidoException>(() => Contato.Criar(telefone: null, email: " "));

    [Theory]
    [InlineData("11987654321", "11987654321")]
    [InlineData("(11) 98765-4321", "11987654321")]
    [InlineData("1133334444", "1133334444")]
    public void TelefoneComDddEhAceitoSoComDigitos(string informado, string esperado) =>
        Assert.Equal(esperado, Contato.Criar(informado, email: null).Telefone);

    [Theory]
    [InlineData("98765432")]
    [InlineData("119876543210")]
    public void TelefoneSemDddOuComDigitosDemaisEhRecusado(string telefone) =>
        Assert.Throws<ContatoInvalidoException>(() => Contato.Criar(telefone, email: null));

    [Theory]
    [InlineData("carla")]
    [InlineData("carla@")]
    [InlineData("Carla Mendes <carla@exemplo.com>")]
    public void EmailInvalidoEhRecusado(string email) =>
        Assert.Throws<ContatoInvalidoException>(() => Contato.Criar(telefone: null, email));

    [Fact]
    public void ContatoSoComEmailNaoTemTelefone()
    {
        var contato = Contato.Criar(telefone: null, " carla@exemplo.com ");

        Assert.True(contato.TemEmail);
        Assert.False(contato.TemTelefone);
        Assert.Equal("carla@exemplo.com", contato.Email);
    }

    [Fact]
    public void ContatoSoComTelefoneNaoTemEmail()
    {
        var contato = Contato.Criar("11987654321", email: null);

        Assert.True(contato.TemTelefone);
        Assert.False(contato.TemEmail);
    }

    [Theory]
    [InlineData("+55 (11) 98765-4321", "11987654321")]
    [InlineData("5511987654321", "11987654321")]
    [InlineData("11987654321", "11987654321")]
    [InlineData("(21) 3333-4444", "2133334444")]
    public void NormalizarTelefoneTiraFormatacaoECodigoDoPais(string informado, string esperado) =>
        Assert.Equal(esperado, Contato.NormalizarTelefone(informado));
}
