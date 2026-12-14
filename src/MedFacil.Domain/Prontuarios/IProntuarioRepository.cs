namespace MedFacil.Domain.Prontuarios;

public interface IProntuarioRepository
{
    Task<Prontuario?> ObterDoPaciente(Guid pacienteId);

    Task<Prontuario?> ObterPelaConsulta(Guid consultaId);

    Task Adicionar(Prontuario prontuario);

    Task Atualizar(Prontuario prontuario);

    Task Excluir(Prontuario prontuario);
}
