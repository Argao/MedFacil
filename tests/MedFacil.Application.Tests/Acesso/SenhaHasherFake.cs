using MedFacil.Application.Acesso;

namespace MedFacil.Application.Tests.Acesso;

public sealed class SenhaHasherFake : ISenhaHasher
{
    public string Gerar(string senha) => $"hash:{senha}";

    public bool Confere(SenhaInformada senha) => senha.Hash == Gerar(senha.Senha);
}
