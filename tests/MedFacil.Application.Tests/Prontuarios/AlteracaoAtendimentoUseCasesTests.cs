using MedFacil.Application.Prontuarios;
using MedFacil.Domain.Common;
using MedFacil.Domain.Prontuarios;
using MedFacil.Domain.Tests.Fakes;

namespace MedFacil.Application.Tests.Prontuarios;

public class AlteracaoAtendimentoUseCasesTests
{
    private readonly CenarioProntuario _cenario = new();

    private readonly Guid _consultaId = Guid.NewGuid();

    [Fact]
    public async Task CA05_EditarSalvaOsNovosDados()
    {
        EmEdicao();

        var prontuario = await new EditarAtendimentoUseCaseConcreteClass(_cenario.Prontuarios, _cenario.DaAna)
            .Executar(new AtendimentoInput(_consultaId, CenarioProntuario.Dados("Encaminhar ao neurologista")));

        Assert.Equal("Encaminhar ao neurologista", Assert.Single(prontuario.Atendimentos).Conduta);
        Assert.Equal(1, _cenario.Prontuarios.Atualizacoes);
    }

    [Fact]
    public async Task CA06_ExcluirRemoveESalva()
    {
        EmEdicao();

        var prontuario = await new ExcluirAtendimentoUseCaseConcreteClass(_cenario.Prontuarios, _cenario.DaAna).Executar(_consultaId);

        Assert.Empty(prontuario.Atendimentos);
        Assert.Equal(1, _cenario.Prontuarios.Atualizacoes);
    }

    [Fact]
    public async Task FinalizarUsaOMomentoAtual()
    {
        EmEdicao();

        var prontuario = await new FinalizarAtendimentoUseCaseConcreteClass(_cenario.Prontuarios, _cenario.DaAna).Executar(_consultaId);

        var atendimento = Assert.Single(prontuario.Atendimentos);
        Assert.Equal<(string, DateTime?)>(("Finalizado", RelogioDeTeste.SextaAsOito), (atendimento.Situacao, atendimento.FinalizadoEm));
    }

    [Fact]
    public async Task CA07_EditarFinalizadoNaoSalva()
    {
        _cenario.Com(ProntuarioDeTeste.ComAtendimentoFinalizado(_consultaId));

        await Assert.ThrowsAsync<AtendimentoFinalizadoException>(() => new EditarAtendimentoUseCaseConcreteClass(_cenario.Prontuarios, _cenario.DaAna)
            .Executar(new AtendimentoInput(_consultaId, CenarioProntuario.Dados("Outra"))));
        Assert.Equal(0, _cenario.Prontuarios.Atualizacoes);
    }

    [Fact]
    public async Task CA08_AdendoGuardaOMedicoAutenticado()
    {
        _cenario.Com(ProntuarioDeTeste.ComAtendimentoFinalizado(_consultaId));

        var prontuario = await new AdicionarAdendoUseCaseConcreteClass(_cenario.Prontuarios, _cenario.DoBruno)
            .Executar(new AdendoInput(_consultaId, "Retorno antecipado."));

        var adendo = Assert.Single(Assert.Single(prontuario.Atendimentos).Adendos);
        Assert.Equal(("Retorno antecipado.", ProntuarioDeTeste.BrunoId, RelogioDeTeste.SextaAsOito), (adendo.Texto, adendo.MedicoId, adendo.Em));
    }

    [Fact]
    public async Task CA09_AdendoEmEdicaoEhRecusado()
    {
        EmEdicao();

        await Assert.ThrowsAsync<AdendoEmAtendimentoEmEdicaoException>(() => new AdicionarAdendoUseCaseConcreteClass(_cenario.Prontuarios, _cenario.DaAna)
            .Executar(new AdendoInput(_consultaId, "Texto")));
    }

    [Fact]
    public async Task ConsultaSemAtendimentoEhRecusada() =>
        await Assert.ThrowsAsync<EntidadeNaoEncontradaException>(() =>
            new FinalizarAtendimentoUseCaseConcreteClass(_cenario.Prontuarios, _cenario.DaAna).Executar(Guid.NewGuid()));

    private void EmEdicao() => _cenario.Com(ProntuarioDeTeste.ComAtendimento(_consultaId));
}
