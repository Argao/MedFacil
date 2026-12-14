using MedFacil.Domain.Consultas;
using MedFacil.Domain.Prontuarios;
using MedFacil.Domain.Prontuarios.Services;
using MedFacil.Domain.Prontuarios.Situacoes;
using MedFacil.Domain.Tests.Fakes;

namespace MedFacil.Domain.Tests.Prontuarios.Services;

public class RegistroAtendimentoServiceTests
{
    private readonly ConsultaRepositoryFake _consultas = new();

    private readonly ProntuarioRepositoryFake _prontuarios = new();

    [Fact]
    public async Task CA01_ConsultaRealizadaAbreProntuarioERegistraEmEdicao()
    {
        var consulta = Consulta(builder => builder.Realizada());

        var atendimento = await Servico().Registrar(Registro(consulta, ProntuarioDeTeste.AnaId));

        var prontuario = Assert.Single(_prontuarios.Prontuarios);
        Assert.Equal(consulta.PacienteId, prontuario.PacienteId);
        Assert.Same(SituacoesAtendimento.EmEdicao, atendimento.Situacao);
        Assert.Equal(atendimento, Assert.Single(prontuario.Atendimentos));
        Assert.Equal(1, _prontuarios.Adicoes);
    }

    [Fact]
    public async Task CA02_ConsultaConfirmadaEhRecusada()
    {
        var consulta = Consulta(builder => builder.Confirmada());

        await Assert.ThrowsAsync<AtendimentoNaoPermitidoException>(() => Servico().Registrar(Registro(consulta, ProntuarioDeTeste.AnaId)));
        Assert.Empty(_prontuarios.Prontuarios);
    }

    [Fact]
    public async Task CA03_ConsultaDeOutroMedicoEhRecusada()
    {
        var consulta = Consulta(builder => builder.Realizada());

        await Assert.ThrowsAsync<ConsultaDeOutroMedicoException>(() => Servico().Registrar(Registro(consulta, ProntuarioDeTeste.BrunoId)));
        Assert.Empty(_prontuarios.Prontuarios);
    }

    [Fact]
    public async Task UsaOProntuarioExistenteDoPaciente()
    {
        var consulta = Consulta(builder => builder.Realizada());
        var existente = Prontuario.Abrir(consulta.PacienteId, ProntuarioDeTeste.SegundaAsDez);
        _prontuarios.Com(existente);

        await Servico().Registrar(Registro(consulta, ProntuarioDeTeste.AnaId));

        Assert.Same(existente, Assert.Single(_prontuarios.Prontuarios));
        Assert.Single(existente.Atendimentos);
        Assert.Equal((0, 1), (_prontuarios.Adicoes, _prontuarios.Atualizacoes));
    }

    private Consulta Consulta(Func<ConsultaBuilder, ConsultaBuilder> ajuste)
    {
        var consulta = ajuste(new ConsultaBuilder().DoMedico(ProntuarioDeTeste.AnaId)).Criar();
        _consultas.Com(consulta);
        return consulta;
    }

    private static NovoAtendimento Registro(Consulta consulta, Guid medicoId) =>
        new(ProntuarioDeTeste.Operacao(consulta.Id) with { MedicoId = medicoId }, ProntuarioDeTeste.Dados);

    private RegistroAtendimentoService Servico() => new(_consultas, _prontuarios);
}
