namespace MedFacil.Domain.Assistente.Services;

public interface IDesfazimentoAcaoService
{
    Task<AcaoAssistente> Desfazer(DesfazimentoAcao desfazimento);
}
