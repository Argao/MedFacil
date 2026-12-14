namespace MedFacil.Domain.Prontuarios.Auditoria;

public interface IRegistroAcessoRepository
{
    Task Registrar(AcessoProntuario acesso);
}
