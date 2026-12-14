using System.Reflection;
using MedFacil.Domain.Assistente.IA;
using MedFacil.Domain.Prontuarios;
using MedFacil.Infrastructure.ServicoIA;

namespace MedFacil.API.Tests.ServicoIA;

public class IsolamentoProntuarioTests
{
    private const BindingFlags Membros = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;

    private static readonly string NamespaceProntuarios = typeof(Prontuario).Namespace!;

    public static TheoryData<string> TiposDoServicoIA()
    {
        var tipos = new TheoryData<string>();
        foreach (var tipo in Tipos())
            tipos.Add(tipo.AssemblyQualifiedName!);
        return tipos;
    }

    [Theory]
    [MemberData(nameof(TiposDoServicoIA))]
    public void RN13_TipoDoServicoIANaoReferenciaOProntuario(string nome)
    {
        var tipo = Type.GetType(nome)!;

        Assert.DoesNotContain(TiposReferenciados(tipo), referenciado => EhDoProntuario(referenciado));
    }

    [Fact]
    public void RN13_AVarreduraEnxergaOsTiposDoServicoIA()
    {
        Assert.Contains(typeof(ContextoInterpretacao), Tipos());
        Assert.Contains(typeof(ClaudeServicoIAConcreteAdapter), Tipos());
    }

    private static IEnumerable<Type> Tipos() =>
        DoNamespace(typeof(IServicoIAAdapter)).Concat(DoNamespace(typeof(ClaudeServicoIAConcreteAdapter)));

    private static IEnumerable<Type> DoNamespace(Type referencia) =>
        referencia.Assembly.GetTypes().Where(tipo => tipo.Namespace == referencia.Namespace);

    private static IEnumerable<Type> TiposReferenciados(Type tipo) =>
        tipo.GetFields(Membros).Select(campo => campo.FieldType)
            .Concat(tipo.GetProperties(Membros).Select(propriedade => propriedade.PropertyType))
            .Concat(tipo.GetMethods(Membros).SelectMany(Assinatura))
            .Concat(tipo.GetConstructors(Membros).SelectMany(construtor => construtor.GetParameters().Select(parametro => parametro.ParameterType)))
            .Concat(tipo.GetInterfaces())
            .Append(tipo.BaseType ?? typeof(object))
            .SelectMany(ComArgumentosGenericos);

    private static IEnumerable<Type> Assinatura(MethodInfo metodo) =>
        metodo.GetParameters().Select(parametro => parametro.ParameterType).Append(metodo.ReturnType);

    private static IEnumerable<Type> ComArgumentosGenericos(Type tipo) =>
        tipo.IsGenericType ? tipo.GetGenericArguments().SelectMany(ComArgumentosGenericos).Append(tipo) : [tipo];

    private static bool EhDoProntuario(Type tipo) =>
        tipo.Namespace?.StartsWith(NamespaceProntuarios, StringComparison.Ordinal) == true;
}
