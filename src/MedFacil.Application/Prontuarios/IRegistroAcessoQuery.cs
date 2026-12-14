namespace MedFacil.Application.Prontuarios;

public interface IRegistroAcessoQuery
{
    Task<IReadOnlyList<AcessoProntuarioOutput>> DoPaciente(Guid pacienteId);
}
