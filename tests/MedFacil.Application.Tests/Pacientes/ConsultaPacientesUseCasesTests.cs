using MedFacil.Application.Pacientes;
using MedFacil.Domain.Common;
using MedFacil.Domain.Tests.Fakes;

namespace MedFacil.Application.Tests.Pacientes;

public class ConsultaPacientesUseCasesTests
{
    private readonly PacienteRepositoryFake _pacientes = new PacienteRepositoryFake()
        .Com(PacienteDeTeste.Chamado("Carla Mendes"))
        .Com(PacienteDeTeste.Chamado("Diego Alves"))
        .Com(PacienteDeTeste.Chamado("Marcela Dias"));

    [Fact]
    public async Task CA15_BuscaPorParteDoNome()
    {
        var encontrados = await new BuscarPacientesUseCase(new PacienteQueryFake(_pacientes)).Executar("cel");

        Assert.Equal(["Marcela Dias"], encontrados.Select(paciente => paciente.Nome));
    }

    [Fact]
    public async Task ObterDevolveOPaciente()
    {
        var carla = _pacientes.Pacientes[0];

        var paciente = await new ObterPacienteUseCase(new PacienteQueryFake(_pacientes)).Executar(carla.Id);

        Assert.Equal("Carla Mendes", paciente.Nome);
    }

    [Fact]
    public async Task ObterPacienteInexistenteEhRecusado() =>
        await Assert.ThrowsAsync<EntidadeNaoEncontradaException>(() =>
            new ObterPacienteUseCase(new PacienteQueryFake(_pacientes)).Executar(Guid.NewGuid()));
}
