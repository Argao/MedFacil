using MedFacil.Application.Acesso;
using MedFacil.Domain.Tests.Fakes;
using MedFacil.Domain.Usuarios;

namespace MedFacil.Application.Tests.Acesso;

public class AutenticarUseCaseTests
{
    private static readonly SenhaHasherFake Hasher = new();

    private readonly UsuarioRepositoryFake _usuarios = new UsuarioRepositoryFake()
        .Com(Usuario.DoMedico(new Credencial("ana.souza", Hasher.Gerar("senha-da-ana")), Guid.NewGuid()))
        .Com(Usuario.Secretaria(new Credencial("secretaria", Hasher.Gerar("senha-da-secretaria"))));

    [Fact]
    public async Task CA01_CredenciaisCorretasDevolvemTokenComPerfil()
    {
        var token = await UseCase().Executar(new LoginInput("ana.souza", "senha-da-ana"));

        Assert.Equal(new TokenAcesso { Token = "token-ana.souza", ExpiraEm = GeradorTokenFake.ExpiraEm, Perfil = PerfilAcesso.Medico }, token);
    }

    [Fact]
    public async Task CA01_SecretariaRecebeTokenComPerfilSecretaria()
    {
        var token = await UseCase().Executar(new LoginInput("secretaria", "senha-da-secretaria"));

        Assert.Equal(PerfilAcesso.Secretaria, token.Perfil);
    }

    [Fact]
    public async Task CA02_SenhaErradaEhRecusada() =>
        await Assert.ThrowsAsync<CredenciaisInvalidasException>(() =>
            UseCase().Executar(new LoginInput("ana.souza", "senha-da-secretaria")));

    [Fact]
    public async Task CA02_LoginInexistenteTemAMesmaMensagem()
    {
        var senhaErrada = await Assert.ThrowsAsync<CredenciaisInvalidasException>(() =>
            UseCase().Executar(new LoginInput("ana.souza", "errada")));
        var loginInexistente = await Assert.ThrowsAsync<CredenciaisInvalidasException>(() =>
            UseCase().Executar(new LoginInput("ninguem", "errada")));

        Assert.Equal(senhaErrada.Message, loginInexistente.Message);
    }

    private AutenticarUseCase UseCase() =>
        new(new VerificacaoCredenciaisService(_usuarios, Hasher), new GeradorTokenFake());
}
