namespace MedFacil.Domain.Pacientes.Services;

public interface ICadastroPacienteService
{
    Task<Paciente> Cadastrar(DadosPaciente dados);

    Task<Paciente> Atualizar(AtualizacaoPaciente atualizacao);
}
