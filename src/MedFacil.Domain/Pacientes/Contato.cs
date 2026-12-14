using System.Net.Mail;

namespace MedFacil.Domain.Pacientes;

public sealed record Contato
{
    private const int DigitosTelefoneFixo = 10;

    private const int DigitosCelular = 11;

    private const string CodigoDoBrasil = "55";

    public string? Telefone { get; }

    public string? Email { get; }

    public bool TemTelefone => Telefone is not null;

    public bool TemEmail => Email is not null;

    private Contato(string? telefone, string? email)
    {
        Telefone = telefone;
        Email = email;
    }

    public static Contato Criar(string? telefone, string? email)
    {
        var contato = new Contato(Normalizar(telefone, ApenasDigitos), Normalizar(email, valor => valor.Trim()));
        contato.GarantirQueEhValido();
        return contato;
    }

    public static string NormalizarTelefone(string telefone)
    {
        var digitos = ApenasDigitos(telefone);
        return digitos.Length > DigitosCelular && digitos.StartsWith(CodigoDoBrasil)
            ? digitos[CodigoDoBrasil.Length..]
            : digitos;
    }

    private void GarantirQueEhValido()
    {
        if (!TemTelefone && !TemEmail)
            throw new ContatoInvalidoException("O contato precisa de telefone ou e-mail.");
        if (TemTelefone && Telefone!.Length is not (DigitosTelefoneFixo or DigitosCelular))
            throw new ContatoInvalidoException($"O telefone {Telefone} precisa ter DDD e 8 ou 9 dígitos.");
        if (TemEmail && !EmailValido(Email!))
            throw new ContatoInvalidoException($"O e-mail {Email} não é válido.");
    }

    private static string? Normalizar(string? valor, Func<string, string> normalizacao) =>
        string.IsNullOrWhiteSpace(valor) ? null : normalizacao(valor);

    private static string ApenasDigitos(string telefone) => string.Concat(telefone.Where(char.IsDigit));

    private static bool EmailValido(string email) =>
        MailAddress.TryCreate(email, out var endereco) && endereco.Address == email;
}
