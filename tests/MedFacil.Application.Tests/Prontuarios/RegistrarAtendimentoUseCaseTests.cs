using MedFacil.Application.Prontuarios;
using MedFacil.Domain.Prontuarios.Services;
using MedFacil.Domain.Tests.Fakes;

namespace MedFacil.Application.Tests.Prontuarios;

public class RegistrarAtendimentoUseCaseTests
{
    private readonly CenarioProntuario _cenario = new();

    [Fact]
    public async Task CA01_RegistraComOMedicoAutenticadoEOMomentoAtual()
    {
        var consulta = _cenario.ConsultaRealizadaDaAna();

        var atendimento = await UseCase().Executar(new AtendimentoInput(consulta.Id, CenarioProntuario.Dados("Analgésico")));

        Assert.Equal(("EmEdicao", ProntuarioDeTeste.AnaId, RelogioDeTeste.SextaAsOito), (atendimento.Situacao, atendimento.MedicoId, atendimento.RegistradoEm));
        Assert.Equal("Analgésico", atendimento.Conduta);
        Assert.Single(_cenario.Prontuarios.Prontuarios);
    }

    private RegistrarAtendimentoUseCase UseCase() =>
        new(new RegistroAtendimentoService(_cenario.Consultas, _cenario.Prontuarios), _cenario.DaAna);
}
