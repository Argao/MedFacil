namespace MedFacil.Domain.Pacientes;

public sealed record Cpf
{
    private const int Digitos = 11;

    private const int DigitosBase = 9;

    public string Numero { get; }

    private Cpf(string numero) => Numero = numero;

    public static Cpf Criar(string texto)
    {
        var numero = string.Concat(texto.Where(char.IsDigit));
        if (!Valido(numero))
            throw new CpfInvalidoException(texto.Trim());
        return new Cpf(numero);
    }

    public override string ToString() => Numero;

    private static bool Valido(string numero) =>
        numero.Length == Digitos
        && numero.Distinct().Count() > 1
        && numero == ComDigitosVerificadores(numero[..DigitosBase]);

    private static string ComDigitosVerificadores(string inicio)
    {
        var comPrimeiro = inicio + DigitoVerificador(inicio);
        return comPrimeiro + DigitoVerificador(comPrimeiro);
    }

    private static int DigitoVerificador(string digitos)
    {
        var pesoInicial = digitos.Length + 1;
        var soma = digitos.Select((digito, indice) => (digito - '0') * (pesoInicial - indice)).Sum();
        return soma * 10 % 11 % 10;
    }
}
