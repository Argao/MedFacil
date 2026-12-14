using MedFacil.Domain.Common;
using MedFacil.Domain.Convenios;
using MedFacil.Domain.Pacientes;
using MedFacil.Domain.Pacientes.Services;
using MedFacil.Domain.Tests.Fakes;

namespace MedFacil.Domain.Tests.Pacientes.Services;

public class CadastroPacienteServiceTests
{
    private static readonly Cpf CpfDaCarla = Cpf.Criar("390.533.447-05");

    private readonly PacienteRepositoryFake _pacientes = new();

    private readonly Convenio _saudeMais = Convenio.Cadastrar("Saúde Mais", Dinheiro.Criar(150m));

    private readonly Convenio _vidaPlena = Convenio.Cadastrar("Vida Plena", Dinheiro.Criar(120m));

    public CadastroPacienteServiceTests() => _vidaPlena.Desativar();

    [Fact]
    public async Task CadastrarComConvenioAtivoCriaOPaciente()
    {
        var dados = PacienteDeTeste.Dados("Diego Alves") with { Carteirinha = Carteirinha.Criar(_saudeMais.Id, "SM-1") };

        var paciente = await Servico().Cadastrar(dados);

        Assert.Equal("Diego Alves", paciente.Nome);
        Assert.Equal(dados.Carteirinha, paciente.Carteirinha);
    }

    [Fact]
    public async Task CA11_CpfJaCadastradoEhRecusado()
    {
        _pacientes.Com(Paciente.Cadastrar(PacienteDeTeste.Dados("Carla Mendes") with { Cpf = CpfDaCarla }));

        await Assert.ThrowsAsync<CpfJaCadastradoException>(() =>
            Servico().Cadastrar(PacienteDeTeste.Dados("Outra Pessoa") with { Cpf = CpfDaCarla }));
    }

    [Fact]
    public async Task CA13_CarteirinhaDeConvenioInativoEhRecusada() =>
        await Assert.ThrowsAsync<ConvenioInvalidoException>(() =>
            Servico().Cadastrar(PacienteDeTeste.Dados("Elisa Rocha") with { Carteirinha = Carteirinha.Criar(_vidaPlena.Id, "VP-1") }));

    [Fact]
    public async Task CarteirinhaDeConvenioNaoCadastradoEhRecusada() =>
        await Assert.ThrowsAsync<ConvenioInvalidoException>(() =>
            Servico().Cadastrar(PacienteDeTeste.Dados("Elisa Rocha") with { Carteirinha = Carteirinha.Criar(Guid.NewGuid(), "X-1") }));

    [Fact]
    public async Task AtualizarMantendoOProprioCpfEhAceito()
    {
        var carla = Paciente.Cadastrar(PacienteDeTeste.Dados("Carla Mendes") with { Cpf = CpfDaCarla });
        _pacientes.Com(carla);

        var atualizada = await Servico().Atualizar(new AtualizacaoPaciente(carla.Id, carla.Dados() with { Nome = "Carla M. Souza" }));

        Assert.Equal("Carla M. Souza", atualizada.Nome);
    }

    [Fact]
    public async Task AtualizarParaCpfDeOutroPacienteEhRecusado()
    {
        var carla = Paciente.Cadastrar(PacienteDeTeste.Dados("Carla Mendes") with { Cpf = CpfDaCarla });
        var diego = PacienteDeTeste.Chamado("Diego Alves");
        _pacientes.Com(carla).Com(diego);

        await Assert.ThrowsAsync<CpfJaCadastradoException>(() =>
            Servico().Atualizar(new AtualizacaoPaciente(diego.Id, diego.Dados() with { Cpf = CpfDaCarla })));
        Assert.Equal(PacienteDeTeste.CpfPadrao, diego.Cpf.Numero);
    }

    [Fact]
    public async Task CA13_AtualizarParaConvenioInativoEhRecusado()
    {
        var diego = PacienteDeTeste.Chamado("Diego Alves");
        _pacientes.Com(diego);
        var dados = diego.Dados() with { Carteirinha = Carteirinha.Criar(_vidaPlena.Id, "VP-1") };

        await Assert.ThrowsAsync<ConvenioInvalidoException>(() => Servico().Atualizar(new AtualizacaoPaciente(diego.Id, dados)));
        Assert.Null(diego.Carteirinha);
    }

    [Fact]
    public async Task AtualizarPacienteInexistenteEhRecusado() =>
        await Assert.ThrowsAsync<EntidadeNaoEncontradaException>(() =>
            Servico().Atualizar(new AtualizacaoPaciente(Guid.NewGuid(), PacienteDeTeste.Dados("Ninguém"))));

    private CadastroPacienteService Servico() =>
        new(_pacientes, new ConvenioRepositoryFake().Com(_saudeMais).Com(_vidaPlena));
}
