using MedFacil.Application.Prontuarios;
using MedFacil.Domain.Consultas;
using MedFacil.Domain.Prontuarios;
using MedFacil.Domain.Tests.Fakes;
using Microsoft.Extensions.Time.Testing;

namespace MedFacil.Application.Tests.Prontuarios;

public sealed class CenarioProntuario
{
    public ConsultaRepositoryFake Consultas { get; } = new();

    public ProntuarioRepositoryFake Prontuarios { get; } = new();

    public FakeTimeProvider Relogio { get; } = RelogioDeTeste.NaSextaAsOito();

    public ContextoAtendimento DaAna => new(new UsuarioAtualFake(ProntuarioDeTeste.AnaId), Relogio);

    public ContextoAtendimento DoBruno => new(new UsuarioAtualFake(ProntuarioDeTeste.BrunoId), Relogio);

    public static DadosClinicosInput Dados(string conduta) => new()
    {
        Queixa = "Dor de cabeça",
        Exame = "Sem alterações",
        HipoteseDiagnostica = "Cefaleia tensional",
        Conduta = conduta,
    };

    public Consulta ConsultaRealizadaDaAna()
    {
        var consulta = new ConsultaBuilder().DoMedico(ProntuarioDeTeste.AnaId).Realizada().Criar();
        Consultas.Com(consulta);
        return consulta;
    }

    public Prontuario ProntuarioVazio() => Com(Prontuario.Abrir(Guid.NewGuid(), RelogioDeTeste.SextaAsOito));

    public Prontuario Com(Prontuario prontuario)
    {
        Prontuarios.Com(prontuario);
        return prontuario;
    }
}
