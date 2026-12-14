using MedFacil.Application.Convenios;
using MedFacil.Application.Pacientes;
using MedFacil.Domain.Common;
using MedFacil.Domain.Convenios;
using MedFacil.Domain.Pacientes;
using MedFacil.Domain.Pacientes.Services;
using MedFacil.Domain.Tests.Fakes;

namespace MedFacil.Application.Tests.Pacientes;

public class CadastrarPacienteUseCaseTests
{
    private readonly PacienteRepositoryFake _pacientes = new();

    private readonly Convenio _vidaPlena = Convenio.Cadastrar("Vida Plena", Dinheiro.Criar(120m));

    [Fact]
    public async Task CA09_CadastraESalvaOPaciente()
    {
        var paciente = await UseCase().Executar(EntradasDeTeste.Paciente("Gabriela Nunes"));

        Assert.Equal("52998224725", paciente.Cpf);
        Assert.Equal("11987654321", paciente.Telefone);
        Assert.Equal(paciente.Id, Assert.Single(_pacientes.Pacientes).Id);
    }

    [Fact]
    public async Task CA11_CpfDuplicadoNaoSalva()
    {
        await UseCase().Executar(EntradasDeTeste.Paciente("Gabriela Nunes"));

        await Assert.ThrowsAsync<CpfJaCadastradoException>(() => UseCase().Executar(EntradasDeTeste.Paciente("Outra")));
        Assert.Single(_pacientes.Pacientes);
    }

    [Fact]
    public async Task CA13_ConvenioInativoNaoSalva()
    {
        _vidaPlena.Desativar();
        var input = EntradasDeTeste.Paciente("Elisa Rocha") with { Carteirinha = new CarteirinhaInput(_vidaPlena.Id, "VP-1") };

        await Assert.ThrowsAsync<ConvenioInvalidoException>(() => UseCase().Executar(input));
        Assert.Empty(_pacientes.Pacientes);
    }

    [Fact]
    public async Task CarteirinhaDeConvenioAtivoVaiParaASaida()
    {
        var input = EntradasDeTeste.Paciente("Diego Alves") with { Carteirinha = new CarteirinhaInput(_vidaPlena.Id, "VP-1") };

        var paciente = await UseCase().Executar(input);

        Assert.Equal(new CarteirinhaOutput(_vidaPlena.Id, "VP-1"), paciente.Carteirinha);
    }

    private CadastrarPacienteUseCase UseCase() =>
        new(new CadastroPacienteService(_pacientes, new ConvenioRepositoryFake().Com(_vidaPlena)), _pacientes);
}
