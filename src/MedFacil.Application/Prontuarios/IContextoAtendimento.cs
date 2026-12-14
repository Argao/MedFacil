using MedFacil.Domain.Prontuarios;

namespace MedFacil.Application.Prontuarios;

public interface IContextoAtendimento
{
    OperacaoAtendimento Operacao(Guid consultaId);
}
