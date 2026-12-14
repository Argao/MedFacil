using MedFacil.Domain.Common;
using MedFacil.Domain.Medicos;

namespace MedFacil.Application.Medicos;

public sealed class AtualizarMedicoUseCase(IMedicoRepository medicos)
{
    public async Task<MedicoOutput> Executar(AtualizarMedicoInput input)
    {
        var medico = await medicos.ObterPorId(input.Id) ?? throw new EntidadeNaoEncontradaException("Médico", input.Id);
        medico.Atualizar(input.Dados.ParaDados());
        await medicos.Atualizar(medico);
        return MedicoOutput.De(medico);
    }
}
