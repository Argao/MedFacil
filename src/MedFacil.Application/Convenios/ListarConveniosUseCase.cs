using MedFacil.Domain.Convenios;

namespace MedFacil.Application.Convenios;

public sealed class ListarConveniosUseCase(IConvenioRepository convenios)
{
    public async Task<IReadOnlyList<ConvenioOutput>> Executar() =>
        (await convenios.Listar()).Select(ConvenioOutput.De).ToList();
}
