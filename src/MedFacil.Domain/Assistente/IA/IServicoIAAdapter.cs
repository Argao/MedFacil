namespace MedFacil.Domain.Assistente.IA;

public interface IServicoIAAdapter
{
    Task<InterpretacaoMensagem> Interpretar(ContextoInterpretacao contexto);
}
