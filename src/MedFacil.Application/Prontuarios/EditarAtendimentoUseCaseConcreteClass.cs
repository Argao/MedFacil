using MedFacil.Domain.Prontuarios;

namespace MedFacil.Application.Prontuarios;

public sealed class EditarAtendimentoUseCaseConcreteClass(
    IProntuarioRepository prontuarios,
    IContextoAtendimento contexto)
    : AlteracaoAtendimentoUseCaseAbstractClass<AtendimentoInput>(prontuarios, contexto)
{
    protected override Guid ConsultaDe(AtendimentoInput entrada) => entrada.ConsultaId;

    protected override void Alterar(Prontuario prontuario, AlteracaoSolicitada<AtendimentoInput> alteracao) =>
        prontuario.EditarAtendimento(new EdicaoAtendimento(alteracao.Operacao, alteracao.Entrada.Dados.ParaDados()));
}
