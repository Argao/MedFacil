using MedFacil.Domain.Prontuarios;

namespace MedFacil.Domain.Tests.Fakes;

public static class ProntuarioDeTeste
{
    public static readonly Guid AnaId = Guid.NewGuid();

    public static readonly Guid BrunoId = Guid.NewGuid();

    public static readonly DateTime SegundaAsDez = new(2026, 12, 7, 10, 0, 0);

    public static readonly DadosClinicos Dados = new()
    {
        Queixa = "Dor de cabeça há 3 dias",
        Exame = "PA 12x8, sem sinais de alarme",
        HipoteseDiagnostica = "Cefaleia tensional",
        Conduta = "Analgésico e retorno se piorar",
    };

    public static OperacaoAtendimento Operacao(Guid consultaId) =>
        new() { ConsultaId = consultaId, MedicoId = AnaId, Em = SegundaAsDez };

    public static Prontuario ComAtendimento(Guid consultaId)
    {
        var prontuario = Prontuario.Abrir(Guid.NewGuid(), SegundaAsDez);
        prontuario.RegistrarAtendimento(new NovoAtendimento(Operacao(consultaId), Dados));
        return prontuario;
    }

    public static Prontuario ComAtendimentoFinalizado(Guid consultaId)
    {
        var prontuario = ComAtendimento(consultaId);
        prontuario.FinalizarAtendimento(Operacao(consultaId) with { Em = SegundaAsDez.AddMinutes(30) });
        return prontuario;
    }
}
