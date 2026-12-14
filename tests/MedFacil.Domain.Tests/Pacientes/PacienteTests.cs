using MedFacil.Domain.Convenios;
using MedFacil.Domain.Pacientes;
using MedFacil.Domain.Tests.Fakes;

namespace MedFacil.Domain.Tests.Pacientes;

public class PacienteTests
{
    [Fact]
    public void CA09_CadastrarComDadosValidos()
    {
        var dados = PacienteDeTeste.Dados("Carla Mendes");

        var paciente = Paciente.Cadastrar(dados);

        Assert.NotEqual(Guid.Empty, paciente.Id);
        Assert.Equal("Carla Mendes", paciente.Nome);
        Assert.Equal(dados.Cpf, paciente.Cpf);
        Assert.Equal(dados.Contato, paciente.Contato);
        Assert.Null(paciente.Carteirinha);
    }

    [Fact]
    public void CA12_SemContatoEhRecusado() =>
        Assert.Throws<ContatoInvalidoException>(() =>
            Paciente.Cadastrar(PacienteDeTeste.Dados("Carla Mendes") with { Contato = Contato.Criar(null, null) }));

    [Fact]
    public void NomeVazioEhRecusado() =>
        Assert.Throws<PacienteInvalidoException>(() => Paciente.Cadastrar(PacienteDeTeste.Dados(" ")));

    [Fact]
    public void AtualizarTrocaContatoECarteirinha()
    {
        var paciente = PacienteDeTeste.Chamado("Diego Alves");
        var contato = Contato.Criar(telefone: null, "diego@exemplo.com");
        var carteirinha = Carteirinha.Criar(Guid.NewGuid(), "SM-1");

        paciente.Atualizar(PacienteDeTeste.Dados("Diego Alves Souza") with { Contato = contato, Carteirinha = carteirinha });

        Assert.Equal("Diego Alves Souza", paciente.Nome);
        Assert.Equal(contato, paciente.Contato);
        Assert.Equal(carteirinha, paciente.CarteirinhaParaConvenio());
    }

    [Fact]
    public void RN06_PacienteSemCarteirinhaNaoPodeUsarConvenio() =>
        Assert.Throws<ConvenioInvalidoException>(PacienteDeTeste.Chamado("Carla Mendes").CarteirinhaParaConvenio);
}
