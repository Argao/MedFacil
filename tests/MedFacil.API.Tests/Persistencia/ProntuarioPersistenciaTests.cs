using MedFacil.Domain.Consultas;
using MedFacil.Domain.Prontuarios;
using MedFacil.Domain.Prontuarios.Auditoria;
using MedFacil.Domain.Prontuarios.Situacoes;
using MedFacil.Infrastructure.Persistence;
using MedFacil.Infrastructure.Queries;
using MedFacil.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Time.Testing;

namespace MedFacil.API.Tests.Persistencia;

public sealed class ProntuarioPersistenciaTests : IDisposable
{
    private static readonly DateTime SegundaAsDez = new(2026, 12, 7, 10, 0, 0);

    private readonly BancoEmMemoria _banco = new();

    private readonly FakeTimeProvider _relogio = new(new DateTimeOffset(SegundaAsDez, TimeSpan.Zero));

    [Fact]
    public async Task ProntuarioSalvoEhRecarregadoComAtendimentosAdendosESituacao()
    {
        var consulta = await SalvarConsulta();
        var prontuario = ProntuarioComAtendimento(consulta.Id);
        prontuario.AtualizarAntecedentes(new Antecedentes { Alergias = "Dipirona", Doencas = "", Medicamentos = "" }, SegundaAsDez);
        await Salvar(prontuario);
        await Alterar(consulta.Id, existente =>
        {
            existente.FinalizarAtendimento(Operacao(consulta.Id, 30));
            existente.AdicionarAdendo(new NovoAdendo(Operacao(consulta.Id, 60), "Melhorou."));
        });

        using var contexto = _banco.NovoContexto();
        var recarregado = await new ProntuarioRepository(contexto).ObterDoPaciente(DadosIniciais.CarlaMendesId);

        Assert.Equal("Dipirona", recarregado!.Antecedentes.Alergias);
        Assert.Equal(SegundaAsDez.AddMinutes(60), recarregado.UltimoRegistroEm);
        var atendimento = Assert.Single(recarregado.Atendimentos);
        Assert.Same(SituacoesAtendimento.Finalizado, atendimento.Situacao);
        Assert.Equal(Dados(), atendimento.Dados);
        Assert.Equal(SegundaAsDez.AddMinutes(30), atendimento.FinalizadoEm);
        var adendo = Assert.Single(atendimento.Adendos);
        Assert.Equal(("Melhorou.", DadosIniciais.AnaSouzaId, SegundaAsDez.AddMinutes(60)), (adendo.Texto, adendo.MedicoId, adendo.Em));
    }

    [Fact]
    public async Task ObterPelaConsultaAchaOProntuarioDoAtendimento()
    {
        var consulta = await SalvarConsulta();
        var prontuario = ProntuarioComAtendimento(consulta.Id);
        await Salvar(prontuario);

        using var contexto = _banco.NovoContexto();
        var repositorio = new ProntuarioRepository(contexto);

        Assert.Equal(prontuario.Id, (await repositorio.ObterPelaConsulta(consulta.Id))!.Id);
        Assert.Null(await repositorio.ObterPelaConsulta(Guid.NewGuid()));
    }

    [Fact]
    public async Task ExcluirAtendimentoEmEdicaoRemoveDoBanco()
    {
        var consulta = await SalvarConsulta();
        await Salvar(ProntuarioComAtendimento(consulta.Id));

        await Alterar(consulta.Id, existente => existente.ExcluirAtendimento(Operacao(consulta.Id, 5)));

        using var contexto = _banco.NovoContexto();
        Assert.Empty((await new ProntuarioRepository(contexto).ObterDoPaciente(DadosIniciais.CarlaMendesId))!.Atendimentos);
    }

    [Fact]
    public async Task BancoRecusaDoisAtendimentosParaAMesmaConsulta()
    {
        var consulta = await SalvarConsulta();
        await Salvar(ProntuarioComAtendimento(consulta.Id));
        using var contexto = _banco.NovoContexto();
        var outro = Prontuario.Abrir(DadosIniciais.DiegoAlvesId, SegundaAsDez);
        outro.RegistrarAtendimento(new NovoAtendimento(Operacao(consulta.Id, 0), Dados()));

        await Assert.ThrowsAsync<DbUpdateException>(() => new ProntuarioRepository(contexto).Adicionar(outro));
    }

    [Fact]
    public async Task CA13_LeituraPeloRepositorioAuditadoGeraRegistroDeLeitura()
    {
        var consulta = await SalvarConsulta();
        var prontuario = ProntuarioComAtendimento(consulta.Id);
        await Salvar(prontuario);

        using (var contexto = _banco.NovoContexto())
        {
            var auditado = Auditado(contexto);
            await auditado.ObterDoPaciente(DadosIniciais.CarlaMendesId);
            await auditado.ObterPelaConsulta(consulta.Id);
            await auditado.ObterDoPaciente(DadosIniciais.DiegoAlvesId);
        }

        var registros = Registros();
        Assert.Equal(2, registros.Count);
        Assert.All(registros, registro => Assert.Equal(
            (prontuario.Id, DadosIniciais.CarlaMendesId, DadosIniciais.AnaSouzaUsuarioId, TipoAcessoProntuario.Leitura, SegundaAsDez),
            (registro.ProntuarioId, registro.PacienteId, registro.UsuarioId, registro.Tipo, registro.Em)));
    }

    [Fact]
    public async Task CA13_EscritaPeloRepositorioAuditadoGeraRegistroDeAlteracao()
    {
        var consulta = await SalvarConsulta();
        var prontuario = ProntuarioComAtendimento(consulta.Id);

        using (var contexto = _banco.NovoContexto())
        {
            var auditado = Auditado(contexto);
            await auditado.Adicionar(prontuario);
            prontuario.FinalizarAtendimento(Operacao(consulta.Id, 30));
            await auditado.Atualizar(prontuario);
        }

        Assert.Equal([TipoAcessoProntuario.Alteracao, TipoAcessoProntuario.Alteracao], Registros().Select(registro => registro.Tipo));
    }

    [Fact]
    public async Task ExcluirProntuarioMantemOsRegistrosDeAcesso()
    {
        var consulta = await SalvarConsulta();
        var prontuario = ProntuarioComAtendimento(consulta.Id);

        using (var contexto = _banco.NovoContexto())
        {
            var auditado = Auditado(contexto);
            await auditado.Adicionar(prontuario);
            await auditado.Excluir(prontuario);
        }

        using var verificacao = _banco.NovoContexto();
        Assert.Empty(verificacao.Prontuarios);
        Assert.Equal(2, Registros().Count);
    }

    [Fact]
    public async Task CA14_RegistroAcessoQueryTrazLoginTipoEDataEmOrdem()
    {
        var consulta = await SalvarConsulta();
        var prontuario = ProntuarioComAtendimento(consulta.Id);
        using (var contexto = _banco.NovoContexto())
        {
            var auditado = Auditado(contexto);
            await auditado.Adicionar(prontuario);
            _relogio.Advance(TimeSpan.FromMinutes(10));
            await auditado.ObterDoPaciente(DadosIniciais.CarlaMendesId);
        }

        using var leitura = _banco.NovoContexto();
        var acessos = await new RegistroAcessoQuery(leitura).DoPaciente(DadosIniciais.CarlaMendesId);

        Assert.Equal(
            [("ana.souza", "Alteracao", SegundaAsDez), ("ana.souza", "Leitura", SegundaAsDez.AddMinutes(10))],
            acessos.Select(acesso => (acesso.Login, acesso.Tipo, acesso.Em)));
        Assert.Empty(await new RegistroAcessoQuery(leitura).DoPaciente(DadosIniciais.DiegoAlvesId));
    }

    public void Dispose() => _banco.Dispose();

    private static DadosClinicos Dados() => new()
    {
        Queixa = "Dor de cabeça",
        Exame = "Sem alterações",
        HipoteseDiagnostica = "Cefaleia tensional",
        Conduta = "Analgésico",
    };

    private static OperacaoAtendimento Operacao(Guid consultaId, int minutos) =>
        new() { ConsultaId = consultaId, MedicoId = DadosIniciais.AnaSouzaId, Em = SegundaAsDez.AddMinutes(minutos) };

    private static Prontuario ProntuarioComAtendimento(Guid consultaId)
    {
        var prontuario = Prontuario.Abrir(DadosIniciais.CarlaMendesId, SegundaAsDez);
        prontuario.RegistrarAtendimento(new NovoAtendimento(Operacao(consultaId, 0), Dados()));
        return prontuario;
    }

    private ProntuarioRepositoryAuditadoConcreteDecorator Auditado(MedFacilDbContext contexto) => new(
        new ProntuarioRepository(contexto),
        new AuditoriaProntuario(new RegistroAcessoRepository(contexto, _relogio), new UsuarioAtualDaAna()));

    private List<RegistroAcessoProntuario> Registros()
    {
        using var contexto = _banco.NovoContexto();
        return contexto.RegistrosAcessoProntuario.OrderBy(registro => registro.Em).ToList();
    }

    private async Task<Consulta> SalvarConsulta()
    {
        using var contexto = _banco.NovoContexto();
        var consulta = await ConsultasDeTeste.PrimeiraConsultaDaCarla(contexto, DadosIniciais.AnaSouzaId);
        await new ConsultaRepository(contexto).Adicionar(consulta);
        return consulta;
    }

    private async Task Salvar(Prontuario prontuario)
    {
        using var contexto = _banco.NovoContexto();
        await new ProntuarioRepository(contexto).Adicionar(prontuario);
    }

    private async Task Alterar(Guid consultaId, Action<Prontuario> alteracao)
    {
        using var contexto = _banco.NovoContexto();
        var repositorio = new ProntuarioRepository(contexto);
        var prontuario = (await repositorio.ObterPelaConsulta(consultaId))!;
        alteracao(prontuario);
        await repositorio.Atualizar(prontuario);
    }

    private sealed class UsuarioAtualDaAna : Domain.Common.IUsuarioAtual
    {
        public Guid UsuarioId => DadosIniciais.AnaSouzaUsuarioId;

        public Guid MedicoId => DadosIniciais.AnaSouzaId;
    }
}
