using MedFacil.Domain.Common;
using MedFacil.Domain.Convenios;

namespace MedFacil.Application.Convenios;

public sealed class CadastrarConvenioUseCase(IConvenioRepository convenios)
{
    public async Task<ConvenioOutput> Executar(ConvenioInput input)
    {
        var convenio = Convenio.Cadastrar(input.Nome, Dinheiro.Criar(input.ValorConsulta));
        await convenios.Adicionar(convenio);
        return ConvenioOutput.De(convenio);
    }
}
