namespace MedFacil.Application.Assistente;

public interface IConsultaAlvoQuery
{
    Task<ConsultaAlvo?> ProximaDoTelefone(TelefoneEmData busca);
}
