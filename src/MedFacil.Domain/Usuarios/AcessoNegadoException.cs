using MedFacil.Domain.Common;

namespace MedFacil.Domain.Usuarios;

public sealed class AcessoNegadoException(string motivo) : DomainException(motivo);
