using MedFacil.Application.Acesso;
using Microsoft.AspNetCore.Identity;

namespace MedFacil.Infrastructure.Acesso;

public sealed class SenhaHasher : ISenhaHasher
{
    private static readonly object SemUsuario = new();

    private readonly PasswordHasher<object> _hasher = new();

    public string Gerar(string senha) => _hasher.HashPassword(SemUsuario, senha);

    public bool Confere(SenhaInformada senha) =>
        _hasher.VerifyHashedPassword(SemUsuario, senha.Hash, senha.Senha) != PasswordVerificationResult.Failed;
}
