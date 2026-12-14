using MedFacil.Domain.Prontuarios;

namespace MedFacil.Application.Prontuarios;

public sealed class ExcluirAtendimentoUseCaseConcreteClass(
    IProntuarioRepository prontuarios,
    IContextoAtendimento contexto)
    : AlteracaoAtendimentoUseCaseAbstractClass<Guid>(prontuarios, contexto)
{
    protected override Guid ConsultaDe(Guid entrada) => entrada;

    protected override void Alterar(Prontuario prontuario, AlteracaoSolicitada<Guid> alteracao) =>
        prontuario.ExcluirAtendimento(alteracao.Operacao);
}
