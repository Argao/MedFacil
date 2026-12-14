using MedFacil.Application.Prontuarios;
using MedFacil.Domain.Common;
using MedFacil.Domain.Prontuarios;
using MedFacil.Domain.Tests.Fakes;

namespace MedFacil.Application.Tests.Prontuarios;

public class ProntuarioUseCasesTests
{
    private readonly CenarioProntuario _cenario = new();

    [Fact]
    public async Task PacienteSemProntuarioDevolveProntuarioVazio()
    {
        var pacienteId = Guid.NewGuid();

        var prontuario = await new ObterProntuarioUseCase(_cenario.Prontuarios).Executar(pacienteId);

        Assert.Equal(pacienteId, prontuario.PacienteId);
        Assert.Empty(prontuario.Atendimentos);
        Assert.Equal(string.Empty, prontuario.Antecedentes.Alergias);
        Assert.Null(prontuario.UltimoRegistroEm);
    }

    [Fact]
    public async Task CA10_AtendimentosVemEmOrdemDeData()
    {
        var primeira = Guid.NewGuid();
        var segunda = Guid.NewGuid();
        var existente = _cenario.ProntuarioVazio();
        existente.RegistrarAtendimento(new NovoAtendimento(ProntuarioDeTeste.Operacao(segunda) with { Em = ProntuarioDeTeste.SegundaAsDez.AddDays(7) }, ProntuarioDeTeste.Dados));
        existente.RegistrarAtendimento(new NovoAtendimento(ProntuarioDeTeste.Operacao(primeira), ProntuarioDeTeste.Dados));

        var prontuario = await new ObterProntuarioUseCase(_cenario.Prontuarios).Executar(existente.PacienteId);

        Assert.Equal([primeira, segunda], prontuario.Atendimentos.Select(atendimento => atendimento.ConsultaId));
    }

    [Fact]
    public async Task CA11_AtualizarAntecedentesAbreOProntuarioSeNaoExiste()
    {
        var pacienteId = Guid.NewGuid();
        var antecedentes = new AntecedentesInput { Alergias = "Dipirona", Doencas = "Hipertensão", Medicamentos = "Losartana" };

        var prontuario = await new AtualizarAntecedentesUseCase(_cenario.Prontuarios, _cenario.Relogio)
            .Executar(new AtualizarAntecedentesInput(pacienteId, antecedentes));

        Assert.Equal(("Dipirona", "Hipertensão", "Losartana"), (prontuario.Antecedentes.Alergias, prontuario.Antecedentes.Doencas, prontuario.Antecedentes.Medicamentos));
        Assert.Equal(RelogioDeTeste.SextaAsOito, prontuario.UltimoRegistroEm);
        Assert.Equal(1, _cenario.Prontuarios.Adicoes);
    }

    [Fact]
    public async Task CA11_AtualizarAntecedentesDeProntuarioExistenteSalva()
    {
        var existente = _cenario.ProntuarioVazio();

        await new AtualizarAntecedentesUseCase(_cenario.Prontuarios, _cenario.Relogio)
            .Executar(new AtualizarAntecedentesInput(existente.PacienteId, new AntecedentesInput { Alergias = "Nenhuma", Doencas = "", Medicamentos = "" }));

        Assert.Equal("Nenhuma", existente.Antecedentes.Alergias);
        Assert.Equal((0, 1), (_cenario.Prontuarios.Adicoes, _cenario.Prontuarios.Atualizacoes));
    }

    [Fact]
    public async Task CA15_ExcluirAntesDeVinteAnosEhRecusado()
    {
        var existente = _cenario.ProntuarioVazio();
        _cenario.Relogio.Advance(TimeSpan.FromDays(365 * 5));

        await Assert.ThrowsAsync<ExclusaoProntuarioNaoPermitidaException>(() =>
            new ExcluirProntuarioUseCase(_cenario.Prontuarios, _cenario.Relogio).Executar(existente.PacienteId));
        Assert.Single(_cenario.Prontuarios.Prontuarios);
    }

    [Fact]
    public async Task CA16_ExcluirDepoisDeVinteEUmAnosRemove()
    {
        var existente = _cenario.ProntuarioVazio();
        _cenario.Relogio.Advance(TimeSpan.FromDays(365 * 21));

        await new ExcluirProntuarioUseCase(_cenario.Prontuarios, _cenario.Relogio).Executar(existente.PacienteId);

        Assert.Empty(_cenario.Prontuarios.Prontuarios);
    }

    [Fact]
    public async Task ExcluirProntuarioInexistenteEhRecusado() =>
        await Assert.ThrowsAsync<EntidadeNaoEncontradaException>(() =>
            new ExcluirProntuarioUseCase(_cenario.Prontuarios, _cenario.Relogio).Executar(Guid.NewGuid()));

    [Fact]
    public async Task CA14_ListarAcessosDoPaciente()
    {
        var pacienteId = Guid.NewGuid();
        var acesso = new AcessoProntuarioOutput { UsuarioId = Guid.NewGuid(), Login = "ana.souza", Tipo = "Leitura", Em = RelogioDeTeste.SextaAsOito };

        var acessos = await new ListarAcessosUseCase(new RegistroAcessoQueryFake(pacienteId, acesso)).Executar(pacienteId);

        Assert.Equal([acesso], acessos);
    }
}
