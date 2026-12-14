namespace MedFacil.Domain.Prontuarios.Services;

public interface IRegistroAtendimentoService
{
    Task<Atendimento> Registrar(NovoAtendimento novo);
}
