using MedFacil.Domain.Consultas;
using MedFacil.Domain.Consultas.Services;

namespace MedFacil.Application.Agendamento;

public sealed class RemarcarConsultaUseCase(IRemarcacaoService remarcacao, IConsultaRepository consultas)
{
    public async Task<ConsultaOutput> Executar(RemarcarConsultaInput input)
    {
        var consulta = await consultas.ObterOuFalhar(input.ConsultaId);
        await remarcacao.Remarcar(consulta, input.NovoInicio);
        await consultas.Atualizar(consulta);
        return ConsultaOutput.De(consulta);
    }
}
