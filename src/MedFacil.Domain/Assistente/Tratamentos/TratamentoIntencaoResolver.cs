using MedFacil.Domain.Assistente.IA;

namespace MedFacil.Domain.Assistente.Tratamentos;

public sealed class TratamentoIntencaoResolver(IEnumerable<ITratamentoIntencaoStrategy> tratamentos)
{
    private readonly IReadOnlyDictionary<IntencaoPaciente, ITratamentoIntencaoStrategy> _porIntencao =
        tratamentos.ToDictionary(tratamento => tratamento.Intencao);

    public ITratamentoIntencaoStrategy Para(IntencaoPaciente intencao) =>
        _porIntencao.TryGetValue(intencao, out var tratamento) ? tratamento : throw new MensagemNaoCompreendidaException();
}
