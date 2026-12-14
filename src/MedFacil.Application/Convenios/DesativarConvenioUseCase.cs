using MedFacil.Domain.Common;
using MedFacil.Domain.Convenios;

namespace MedFacil.Application.Convenios;

public sealed class DesativarConvenioUseCase(IConvenioRepository convenios)
{
    public async Task<ConvenioOutput> Executar(Guid id)
    {
        var convenio = await convenios.ObterPorId(id) ?? throw new EntidadeNaoEncontradaException("Convênio", id);
        convenio.Desativar();
        await convenios.Atualizar(convenio);
        return ConvenioOutput.De(convenio);
    }
}
