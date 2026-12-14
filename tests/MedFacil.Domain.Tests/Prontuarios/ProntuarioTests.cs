using MedFacil.Domain.Common;
using MedFacil.Domain.Prontuarios;
using MedFacil.Domain.Prontuarios.Situacoes;
using MedFacil.Domain.Tests.Fakes;

namespace MedFacil.Domain.Tests.Prontuarios;

public class ProntuarioTests
{
    private static readonly DateTime SegundaAsDez = ProntuarioDeTeste.SegundaAsDez;

    private readonly Guid _consultaId = Guid.NewGuid();

    [Fact]
    public void ProntuarioNovoNasceSemAntecedentesNemAtendimentos()
    {
        var pacienteId = Guid.NewGuid();

        var prontuario = Prontuario.Abrir(pacienteId, SegundaAsDez);

        Assert.Equal(pacienteId, prontuario.PacienteId);
        Assert.Equal(Antecedentes.Nenhum, prontuario.Antecedentes);
        Assert.Empty(prontuario.Atendimentos);
        Assert.Equal(SegundaAsDez, prontuario.UltimoRegistroEm);
    }

    [Fact]
    public void RegistrarCriaAtendimentoEmEdicao()
    {
        var atendimento = Assert.Single(ProntuarioDeTeste.ComAtendimento(_consultaId).Atendimentos);

        Assert.Same(SituacoesAtendimento.EmEdicao, atendimento.Situacao);
        Assert.Equal((_consultaId, ProntuarioDeTeste.AnaId, SegundaAsDez), (atendimento.ConsultaId, atendimento.MedicoId, atendimento.RegistradoEm));
        Assert.Equal(ProntuarioDeTeste.Dados, atendimento.Dados);
        Assert.Null(atendimento.FinalizadoEm);
    }

    [Fact]
    public void CA04_SegundoAtendimentoDaMesmaConsultaEhRecusado()
    {
        var prontuario = ProntuarioDeTeste.ComAtendimento(_consultaId);

        Assert.Throws<AtendimentoJaRegistradoException>(() =>
            prontuario.RegistrarAtendimento(new NovoAtendimento(ProntuarioDeTeste.Operacao(_consultaId), ProntuarioDeTeste.Dados)));
        Assert.Single(prontuario.Atendimentos);
    }

    [Fact]
    public void CA05_EditarEmEdicaoTrocaOsDados()
    {
        var prontuario = ProntuarioDeTeste.ComAtendimento(_consultaId);
        var novos = ProntuarioDeTeste.Dados with { Conduta = "Encaminhar ao neurologista" };

        prontuario.EditarAtendimento(new EdicaoAtendimento(ProntuarioDeTeste.Operacao(_consultaId), novos));

        Assert.Equal(novos, Assert.Single(prontuario.Atendimentos).Dados);
    }

    [Fact]
    public void CA06_ExcluirEmEdicaoRemove()
    {
        var prontuario = ProntuarioDeTeste.ComAtendimento(_consultaId);

        prontuario.ExcluirAtendimento(ProntuarioDeTeste.Operacao(_consultaId));

        Assert.Empty(prontuario.Atendimentos);
    }

    [Fact]
    public void FinalizarGuardaAData()
    {
        var atendimento = Assert.Single(ProntuarioDeTeste.ComAtendimentoFinalizado(_consultaId).Atendimentos);

        Assert.Same(SituacoesAtendimento.Finalizado, atendimento.Situacao);
        Assert.Equal(SegundaAsDez.AddMinutes(30), atendimento.FinalizadoEm);
    }

    [Fact]
    public void CA07_EditarFinalizadoEhRecusadoENaoMuda()
    {
        var prontuario = ProntuarioDeTeste.ComAtendimentoFinalizado(_consultaId);
        var edicao = new EdicaoAtendimento(ProntuarioDeTeste.Operacao(_consultaId), ProntuarioDeTeste.Dados with { Queixa = "Outra" });

        Assert.Throws<AtendimentoFinalizadoException>(() => prontuario.EditarAtendimento(edicao));
        Assert.Throws<AtendimentoFinalizadoException>(() => prontuario.ExcluirAtendimento(ProntuarioDeTeste.Operacao(_consultaId)));
        Assert.Equal(ProntuarioDeTeste.Dados, Assert.Single(prontuario.Atendimentos).Dados);
    }

    [Fact]
    public void CA08_AdendoEmFinalizadoGuardaTextoMedicoEData()
    {
        var prontuario = ProntuarioDeTeste.ComAtendimentoFinalizado(_consultaId);
        var operacao = ProntuarioDeTeste.Operacao(_consultaId) with { MedicoId = ProntuarioDeTeste.BrunoId, Em = SegundaAsDez.AddDays(2) };

        prontuario.AdicionarAdendo(new NovoAdendo(operacao, "Paciente relatou melhora por telefone."));

        var adendo = Assert.Single(Assert.Single(prontuario.Atendimentos).Adendos);
        Assert.Equal(("Paciente relatou melhora por telefone.", ProntuarioDeTeste.BrunoId, SegundaAsDez.AddDays(2)), (adendo.Texto, adendo.MedicoId, adendo.Em));
    }

    [Fact]
    public void CA09_AdendoEmEdicaoEhRecusado() =>
        Assert.Throws<AdendoEmAtendimentoEmEdicaoException>(() =>
            ProntuarioDeTeste.ComAtendimento(_consultaId).AdicionarAdendo(new NovoAdendo(ProntuarioDeTeste.Operacao(_consultaId), "Texto")));

    [Fact]
    public void AdendoVazioEhRecusado() =>
        Assert.Throws<AdendoVazioException>(() =>
            ProntuarioDeTeste.ComAtendimentoFinalizado(_consultaId).AdicionarAdendo(new NovoAdendo(ProntuarioDeTeste.Operacao(_consultaId), " ")));

    [Fact]
    public void EditarAtendimentoDeOutroMedicoEhRecusado()
    {
        var prontuario = ProntuarioDeTeste.ComAtendimento(_consultaId);
        var doBruno = ProntuarioDeTeste.Operacao(_consultaId) with { MedicoId = ProntuarioDeTeste.BrunoId };

        Assert.Throws<AtendimentoDeOutroMedicoException>(() => prontuario.EditarAtendimento(new EdicaoAtendimento(doBruno, ProntuarioDeTeste.Dados)));
        Assert.Throws<AtendimentoDeOutroMedicoException>(() => prontuario.ExcluirAtendimento(doBruno));
        Assert.Single(prontuario.Atendimentos);
    }

    [Fact]
    public void AlterarAtendimentoInexistenteEhRecusado() =>
        Assert.Throws<EntidadeNaoEncontradaException>(() =>
            ProntuarioDeTeste.ComAtendimento(_consultaId).FinalizarAtendimento(ProntuarioDeTeste.Operacao(Guid.NewGuid())));

    [Fact]
    public void CA11_AtualizarAntecedentes()
    {
        var prontuario = Prontuario.Abrir(Guid.NewGuid(), SegundaAsDez);
        var antecedentes = new Antecedentes { Alergias = "Dipirona", Doencas = "Hipertensão", Medicamentos = "Losartana 50 mg" };

        prontuario.AtualizarAntecedentes(antecedentes, SegundaAsDez.AddHours(1));

        Assert.Equal(antecedentes, prontuario.Antecedentes);
    }

    [Fact]
    public void TodaEscritaAtualizaUltimoRegistro()
    {
        var prontuario = ProntuarioDeTeste.ComAtendimento(_consultaId);
        var momentos = new List<DateTime>();

        prontuario.AtualizarAntecedentes(Antecedentes.Nenhum, SegundaAsDez.AddHours(1));
        momentos.Add(prontuario.UltimoRegistroEm);
        prontuario.EditarAtendimento(new EdicaoAtendimento(ProntuarioDeTeste.Operacao(_consultaId) with { Em = SegundaAsDez.AddHours(2) }, ProntuarioDeTeste.Dados));
        momentos.Add(prontuario.UltimoRegistroEm);
        prontuario.FinalizarAtendimento(ProntuarioDeTeste.Operacao(_consultaId) with { Em = SegundaAsDez.AddHours(3) });
        momentos.Add(prontuario.UltimoRegistroEm);
        prontuario.AdicionarAdendo(new NovoAdendo(ProntuarioDeTeste.Operacao(_consultaId) with { Em = SegundaAsDez.AddHours(4) }, "Adendo"));
        momentos.Add(prontuario.UltimoRegistroEm);

        Assert.Equal([1, 2, 3, 4], momentos.Select(momento => (int)(momento - SegundaAsDez).TotalHours));
    }

    [Fact]
    public void CA15_ExcluirComUltimoRegistroHaCincoAnosEhRecusado() =>
        Assert.Throws<ExclusaoProntuarioNaoPermitidaException>(() =>
            ProntuarioDeTeste.ComAtendimento(_consultaId).GarantirQuePodeSerExcluido(SegundaAsDez.AddYears(5)));

    [Fact]
    public void CA16_ExcluirComUltimoRegistroHaVinteEUmAnosEhPermitido() =>
        ProntuarioDeTeste.ComAtendimento(_consultaId).GarantirQuePodeSerExcluido(SegundaAsDez.AddYears(21));

    [Fact]
    public void RN10_ExatamenteVinteAnosDepoisEhPermitido() =>
        ProntuarioDeTeste.ComAtendimento(_consultaId).GarantirQuePodeSerExcluido(SegundaAsDez.AddYears(20));
}
