using MedFacil.Domain.Medicos;

namespace MedFacil.Application.Medicos;

public sealed class CadastrarMedicoUseCase(IMedicoRepository medicos)
{
    public async Task<MedicoOutput> Executar(MedicoInput input)
    {
        var medico = Medico.Cadastrar(input.ParaDados());
        await medicos.Adicionar(medico);
        return MedicoOutput.De(medico);
    }
}
