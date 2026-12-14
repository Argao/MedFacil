using MedFacil.Domain.Common;
using MedFacil.Domain.Usuarios;

namespace MedFacil.Domain.Tests.Fakes;

public sealed class UsuarioAtualFake(Guid? medicoId) : IUsuarioAtual
{
    public Guid UsuarioId { get; } = Guid.NewGuid();

    public Guid MedicoId => medicoId ?? throw new AcessoNegadoException("O usuário não é médico.");
}
