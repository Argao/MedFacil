using MedFacil.Domain.Common;
using MedFacil.Domain.Usuarios;
using MedFacil.Infrastructure.Acesso;

namespace MedFacil.API.Autorizacao;

public sealed class UsuarioAtualHttp(IHttpContextAccessor acessor) : IUsuarioAtual
{
    public Guid UsuarioId => Guid.Parse(Claim(ClaimsUsuario.UsuarioId) ?? throw new AcessoNegadoException("Usuário não autenticado."));

    public Guid MedicoId => Guid.Parse(Claim(ClaimsUsuario.MedicoId) ?? throw new AcessoNegadoException("O usuário autenticado não é médico."));

    private string? Claim(string tipo) => acessor.HttpContext?.User.FindFirst(tipo)?.Value;
}
