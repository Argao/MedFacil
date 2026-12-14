using MedFacil.Domain.Common;

namespace MedFacil.Domain.Usuarios;

public sealed class CredenciaisInvalidasException() : DomainException("Login ou senha inválidos.");
