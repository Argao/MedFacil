using MedFacil.Domain.Consultas;
using MedFacil.Domain.Consultas.Services;

namespace MedFacil.Application.Agendamento;

public sealed class AgendarConsultaUseCase(IAgendamentoService agendamento, IConsultaRepository consultas)
{
    public async Task<ConsultaOutput> Executar(AgendarConsultaInput input)
    {
        var consulta = await agendamento.Agendar(input.ParaDados());
        await consultas.Adicionar(consulta);
        return ConsultaOutput.De(consulta);
    }
}
