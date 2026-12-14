using MedFacil.Domain.Usuarios;

namespace MedFacil.Application.Acesso;

public sealed record TokenAcesso
{
    public required string Token { get; init; }

    public required DateTime ExpiraEm { get; init; }

    public required PerfilAcesso Perfil { get; init; }
}
