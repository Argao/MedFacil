namespace MedFacil.Application.Acesso;

public interface ISenhaHasher
{
    string Gerar(string senha);

    bool Confere(SenhaInformada senha);
}
