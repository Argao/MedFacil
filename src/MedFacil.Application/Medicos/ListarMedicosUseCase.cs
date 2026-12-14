namespace MedFacil.Application.Medicos;

public sealed class ListarMedicosUseCase(IMedicoQuery medicos)
{
    public Task<IReadOnlyList<MedicoOutput>> Executar() => medicos.Listar();
}
