using MedFacil.Domain.Common;
using MedFacil.Domain.Prontuarios;

namespace MedFacil.Application.Prontuarios;

public sealed class ContextoAtendimento(IUsuarioAtual usuarioAtual, TimeProvider relogio) : IContextoAtendimento
{
    public OperacaoAtendimento Operacao(Guid consultaId) => new()
    {
        ConsultaId = consultaId,
        MedicoId = usuarioAtual.MedicoId,
        Em = relogio.AgoraLocal(),
    };
}
