using MedFacil.Domain.Common;
using MedFacil.Domain.Prontuarios;

namespace MedFacil.Application.Prontuarios;

public abstract class AlteracaoAtendimentoUseCaseAbstractClass<TEntrada>(
    IProntuarioRepository prontuarios,
    IContextoAtendimento contexto)
{
    public async Task<ProntuarioOutput> Executar(TEntrada entrada)
    {
        var consultaId = ConsultaDe(entrada);
        var prontuario = await prontuarios.ObterPelaConsulta(consultaId)
            ?? throw new EntidadeNaoEncontradaException("Atendimento da consulta", consultaId);
        Alterar(prontuario, new AlteracaoSolicitada<TEntrada>(entrada, contexto.Operacao(consultaId)));
        await prontuarios.Atualizar(prontuario);
        return ProntuarioOutput.De(prontuario);
    }

    protected abstract Guid ConsultaDe(TEntrada entrada);

    protected abstract void Alterar(Prontuario prontuario, AlteracaoSolicitada<TEntrada> alteracao);
}
