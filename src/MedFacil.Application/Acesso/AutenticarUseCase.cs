namespace MedFacil.Application.Acesso;

public sealed class AutenticarUseCase(IVerificacaoCredenciaisService credenciais, IGeradorToken geradorToken)
{
    public async Task<TokenAcesso> Executar(LoginInput login) =>
        geradorToken.Gerar(await credenciais.Verificar(login));
}
