using MedFacil.Domain.Consultas;
using MedFacil.Domain.Lembretes;
using MedFacil.Domain.Lembretes.Situacoes;
using MedFacil.Domain.Pacientes;
using MedFacil.Infrastructure.Persistence;
using MedFacil.Infrastructure.Queries;
using MedFacil.Infrastructure.Repositories;

namespace MedFacil.API.Tests.Persistencia;

public sealed class LembretePersistenciaTests : IDisposable
{
    private static readonly DateTime SegundaAsNove = ConsultasDeTeste.SegundaAsNove;

    private static readonly DateTime SextaAsOito = new(2026, 12, 4, 8, 0, 0);

    private readonly BancoEmMemoria _banco = new();

    [Fact]
    public async Task LembreteSalvoEhRecarregadoComSituacao()
    {
        var lembrete = await SalvarLembrete(await SalvarConsulta());
        await Alterar(lembrete.Id, pendente => pendente.MarcarEnviado(SegundaAsNove.AddHours(-24)));

        using var contexto = _banco.NovoContexto();
        var recarregado = Assert.Single(contexto.Lembretes, item => item.Id == lembrete.Id);

        Assert.Same(SituacoesLembrete.Enviado, recarregado.Situacao);
        Assert.Equal(SegundaAsNove.AddHours(-24), recarregado.EnviarEm);
        Assert.Equal(SegundaAsNove.AddHours(-24), recarregado.EnviadoEm);
    }

    [Fact]
    public async Task ListarPendentesAteTrazSoPendentesVencidos()
    {
        var consulta = await SalvarConsulta();
        var vencido = await SalvarLembrete(consulta);
        var cancelado = await SalvarLembrete(consulta);
        await Alterar(cancelado.Id, lembrete => lembrete.Cancelar());

        using var contexto = _banco.NovoContexto();
        var lembretes = new LembreteRepository(contexto);

        Assert.Equal(vencido.Id, Assert.Single(await lembretes.ListarPendentesAte(SegundaAsNove.AddHours(-24))).Id);
        Assert.Empty(await lembretes.ListarPendentesAte(SegundaAsNove.AddHours(-25)));
    }

    [Fact]
    public async Task PacienteEhRecarregadoComContato()
    {
        using var contexto = _banco.NovoContexto();
        var pacientes = new PacienteRepository(contexto);

        var carla = await pacientes.ObterPorId(DadosIniciais.CarlaMendesId);
        var diego = await pacientes.ObterPorId(DadosIniciais.DiegoAlvesId);

        Assert.True(carla!.Contato!.TemTelefone);
        Assert.True(carla.Contato.TemEmail);
        Assert.Equal(Contato.Criar(telefone: null, "diego.alves@example.com"), diego!.Contato);
    }

    [Fact]
    public async Task MensagemLembreteQueryJuntaPacienteMedicoEContato()
    {
        var consulta = await SalvarConsulta();
        using var contexto = _banco.NovoContexto();

        var mensagem = await new MensagemLembreteQuery(contexto).Montar(consulta.Id);

        Assert.Equal("Carla Mendes", mensagem!.PacienteNome);
        Assert.Equal("Dra. Ana Souza", mensagem.MedicoNome);
        Assert.Equal(SegundaAsNove, mensagem.Inicio);
        Assert.Equal(Contato.Criar("11987654321", "carla.mendes@example.com"), mensagem.Contato);
    }

    [Fact]
    public async Task MensagemDeConsultaInexistenteEhNula()
    {
        using var contexto = _banco.NovoContexto();

        Assert.Null(await new MensagemLembreteQuery(contexto).Montar(Guid.NewGuid()));
    }

    public void Dispose() => _banco.Dispose();

    private async Task<Consulta> SalvarConsulta()
    {
        using var contexto = _banco.NovoContexto();
        var consulta = await ConsultasDeTeste.PrimeiraConsultaDaCarla(contexto, DadosIniciais.AnaSouzaId);
        await new ConsultaRepository(contexto).Adicionar(consulta);
        return consulta;
    }

    private async Task<Lembrete> SalvarLembrete(Consulta consulta)
    {
        using var contexto = _banco.NovoContexto();
        var lembrete = Lembrete.Programar(new ProgramacaoLembrete
        {
            ConsultaId = consulta.Id,
            InicioConsulta = SegundaAsNove,
            Agora = SextaAsOito,
        });
        await new LembreteRepository(contexto).Adicionar(lembrete);
        return lembrete;
    }

    private async Task Alterar(Guid id, Action<Lembrete> alteracao)
    {
        using var contexto = _banco.NovoContexto();
        var lembrete = contexto.Lembretes.Single(item => item.Id == id);
        alteracao(lembrete);
        await new LembreteRepository(contexto).Atualizar(lembrete);
    }
}
