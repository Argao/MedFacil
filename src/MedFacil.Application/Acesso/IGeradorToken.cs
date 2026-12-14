using MedFacil.Domain.Usuarios;

namespace MedFacil.Application.Acesso;

public interface IGeradorToken
{
    TokenAcesso Gerar(Usuario usuario);
}
