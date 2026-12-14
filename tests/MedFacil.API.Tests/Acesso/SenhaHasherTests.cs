using MedFacil.Application.Acesso;
using MedFacil.Infrastructure.Acesso;
using MedFacil.Infrastructure.Persistence;

namespace MedFacil.API.Tests.Acesso;

public class SenhaHasherTests
{
    private readonly SenhaHasher _hasher = new();

    [Fact]
    public void HashGeradoConfereComASenha()
    {
        var hash = _hasher.Gerar("senha-forte");

        Assert.NotEqual("senha-forte", hash);
        Assert.True(_hasher.Confere(new SenhaInformada(hash, "senha-forte")));
    }

    [Fact]
    public void SenhaErradaNaoConfere() =>
        Assert.False(_hasher.Confere(new SenhaInformada(_hasher.Gerar("senha-forte"), "senha-fraca")));

    [Fact]
    public void HashDosDadosIniciaisConfereComASenhaDeDesenvolvimento() =>
        Assert.True(_hasher.Confere(new SenhaInformada(DadosIniciais.SenhaHashSecretaria, "secretaria123")));
}
