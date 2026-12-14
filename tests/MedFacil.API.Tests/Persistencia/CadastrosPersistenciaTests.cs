using MedFacil.Domain.Common;
using MedFacil.Domain.Convenios;
using MedFacil.Domain.Medicos;
using MedFacil.Domain.Pacientes;
using MedFacil.Domain.Tests.Fakes;
using MedFacil.Infrastructure.Persistence;
using MedFacil.Infrastructure.Queries;
using MedFacil.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace MedFacil.API.Tests.Persistencia;

public sealed class CadastrosPersistenciaTests : IDisposable
{
    private readonly BancoEmMemoria _banco = new();

    [Fact]
    public async Task PacienteCadastradoEhRecarregadoComCpfContatoECarteirinha()
    {
        var dados = PacienteDeTeste.Dados("Gabriela Nunes") with
        {
            Contato = Contato.Criar("11912345678", "gabriela@exemplo.com"),
            Carteirinha = Carteirinha.Criar(DadosIniciais.SaudeMaisId, "SM-777"),
        };
        var paciente = Paciente.Cadastrar(dados);
        await Usando(contexto => new PacienteRepository(contexto).Adicionar(paciente));

        using var leitura = _banco.NovoContexto();
        var recarregado = await new PacienteRepository(leitura).ObterPorId(paciente.Id);

        Assert.Equal(dados.Cpf, recarregado!.Cpf);
        Assert.Equal(dados.Contato, recarregado.Contato);
        Assert.Equal(dados.Carteirinha, recarregado.Carteirinha);
    }

    [Fact]
    public async Task BancoRecusaCpfDuplicado()
    {
        await Usando(contexto => new PacienteRepository(contexto).Adicionar(PacienteDeTeste.Chamado("Gabriela Nunes")));

        await Assert.ThrowsAsync<DbUpdateException>(() =>
            Usando(contexto => new PacienteRepository(contexto).Adicionar(PacienteDeTeste.Chamado("Outra Pessoa"))));
    }

    [Fact]
    public async Task IdDoCpfEncontraOPacienteDosDadosIniciais()
    {
        using var contexto = _banco.NovoContexto();
        var repositorio = new PacienteRepository(contexto);

        Assert.Equal(DadosIniciais.CarlaMendesId, await repositorio.IdDoCpf(Cpf.Criar("390.533.447-05")));
        Assert.Null(await repositorio.IdDoCpf(Cpf.Criar(PacienteDeTeste.CpfPadrao)));
    }

    [Fact]
    public async Task BuscaPorParteDoNomeIgnoraMaiusculas()
    {
        using var contexto = _banco.NovoContexto();

        var encontrados = await new PacienteQuery(contexto).BuscarPorNome("ALVES");

        var diego = Assert.Single(encontrados);
        Assert.Equal(DadosIniciais.DiegoAlvesId, diego.Id);
        Assert.Equal("SM-000123", diego.Carteirinha!.Numero);
    }

    [Fact]
    public async Task ObterPacienteDevolveCpfEContato()
    {
        using var contexto = _banco.NovoContexto();

        var carla = await new PacienteQuery(contexto).Obter(DadosIniciais.CarlaMendesId);

        Assert.Equal("39053344705", carla!.Cpf);
        Assert.Equal("11987654321", carla.Telefone);
    }

    [Fact]
    public async Task MedicoAtualizadoTrocaOsHorariosNoBanco()
    {
        var sabado = HorarioAtendimento.Criar(DayOfWeek.Saturday, FaixaHorario.Criar(new TimeOnly(8, 0), new TimeOnly(10, 0)));
        await Usando(async contexto =>
        {
            var repositorio = new MedicoRepository(contexto);
            var medico = (await repositorio.ObterPorId(DadosIniciais.BrunoLimaId))!;
            medico.Atualizar(MedicoDeTeste.Dados() with { Nome = medico.Nome, Horarios = [sabado] });
            await repositorio.Atualizar(medico);
        });

        using var leitura = _banco.NovoContexto();
        var recarregado = await new MedicoRepository(leitura).ObterPorId(DadosIniciais.BrunoLimaId);

        Assert.Equal([sabado], recarregado!.HorariosAtendimento);
        Assert.Equal("Clínica geral", recarregado.Especialidade);
    }

    [Fact]
    public async Task MedicoCadastradoApareceNaListaComEspecialidade()
    {
        await Usando(contexto => new MedicoRepository(contexto).Adicionar(MedicoDeTeste.ComExpedientePadrao()));

        using var leitura = _banco.NovoContexto();
        var medicos = await new MedicoQuery(leitura).Listar();

        Assert.Equal(["Dr. Bruno Lima", "Dra. Ana Souza", "Dra. Ana Souza"], medicos.Select(medico => medico.Nome));
        Assert.Equal(["Cardiologia", "Clínica geral", "Clínica geral"], medicos.Select(medico => medico.Especialidade));
        Assert.Equal(10, medicos[0].Horarios.Count);
    }

    [Fact]
    public async Task ConvenioCadastradoEDesativadoEhRecarregado()
    {
        var convenio = Convenio.Cadastrar("Bem Estar", Dinheiro.Criar(140m));
        await Usando(async contexto =>
        {
            var repositorio = new ConvenioRepository(contexto);
            await repositorio.Adicionar(convenio);
            convenio.Desativar();
            await repositorio.Atualizar(convenio);
        });

        using var leitura = _banco.NovoContexto();
        var convenios = await new ConvenioRepository(leitura).Listar();

        Assert.Equal(["Bem Estar", "Saúde Mais", "Vida Plena"], convenios.Select(item => item.Nome));
        Assert.False(convenios[0].Ativo);
    }

    private async Task Usando(Func<MedFacilDbContext, Task> acao)
    {
        await using var contexto = _banco.NovoContexto();
        await acao(contexto);
    }

    public void Dispose() => _banco.Dispose();
}
