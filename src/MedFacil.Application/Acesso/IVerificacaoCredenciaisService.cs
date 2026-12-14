using MedFacil.Domain.Usuarios;

namespace MedFacil.Application.Acesso;

public interface IVerificacaoCredenciaisService
{
    Task<Usuario> Verificar(LoginInput login);
}
