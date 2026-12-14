using MedFacil.Application.Convenios;
using MedFacil.Application.Pacientes;
using MedFacil.Domain.Common;
using MedFacil.Domain.Convenios;
using MedFacil.Domain.Pacientes.Services;
using MedFacil.Domain.Tests.Fakes;

namespace MedFacil.Application.Tests.Pacientes;

public class AtualizarPacienteUseCaseTests
{
    private readonly PacienteRepositoryFake _pacientes = new();

    private readonly Convenio _saudeMais = Convenio.Cadastrar("Saúde Mais", Dinheiro.Criar(150m));

    [Fact]
    public async Task CA14_TrocaContatoECarteirinhaESalva()
    {
        var diego = PacienteDeTeste.Chamado("Diego Alves");
        _pacientes.Com(diego);
        var dados = EntradasDeTeste.Paciente("Diego Alves") with
        {
            Cpf = diego.Cpf.Numero,
            Telefone = null,
            Email = "diego@exemplo.com",
            Carteirinha = new CarteirinhaInput(_saudeMais.Id, "SM-9"),
        };

        var atualizado = await UseCase().Executar(new AtualizarPacienteInput(diego.Id, dados));

        Assert.Null(atualizado.Telefone);
        Assert.Equal("diego@exemplo.com", diego.Contato.Email);
        Assert.Equal(_saudeMais.Id, diego.CarteirinhaParaConvenio().ConvenioId);
        Assert.Equal(1, _pacientes.Atualizacoes);
    }

    [Fact]
    public async Task CA13_ConvenioInativoNaoSalva()
    {
        _saudeMais.Desativar();
        var diego = PacienteDeTeste.Chamado("Diego Alves");
        _pacientes.Com(diego);
        var dados = EntradasDeTeste.Paciente("Diego Alves") with { Carteirinha = new CarteirinhaInput(_saudeMais.Id, "SM-9") };

        await Assert.ThrowsAsync<ConvenioInvalidoException>(() => UseCase().Executar(new AtualizarPacienteInput(diego.Id, dados)));
        Assert.Equal(0, _pacientes.Atualizacoes);
    }

    private AtualizarPacienteUseCase UseCase() =>
        new(new CadastroPacienteService(_pacientes, new ConvenioRepositoryFake().Com(_saudeMais)), _pacientes);
}
