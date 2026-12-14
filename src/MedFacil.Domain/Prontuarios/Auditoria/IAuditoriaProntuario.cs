namespace MedFacil.Domain.Prontuarios.Auditoria;

public interface IAuditoriaProntuario
{
    Task RegistrarLeitura(Prontuario prontuario);

    Task RegistrarAlteracao(Prontuario prontuario);
}
