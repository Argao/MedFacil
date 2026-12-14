using MedFacil.Domain.Prontuarios;

namespace MedFacil.Application.Prontuarios;

public sealed class AdicionarAdendoUseCaseConcreteClass(
    IProntuarioRepository prontuarios,
    IContextoAtendimento contexto)
    : AlteracaoAtendimentoUseCaseAbstractClass<AdendoInput>(prontuarios, contexto)
{
    protected override Guid ConsultaDe(AdendoInput entrada) => entrada.ConsultaId;

    protected override void Alterar(Prontuario prontuario, AlteracaoSolicitada<AdendoInput> alteracao) =>
        prontuario.AdicionarAdendo(new NovoAdendo(alteracao.Operacao, alteracao.Entrada.Texto));
}
