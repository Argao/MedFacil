namespace MedFacil.Domain.Common;

public interface IUsuarioAtual
{
    Guid UsuarioId { get; }

    Guid MedicoId { get; }
}
