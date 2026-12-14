using MedFacil.Domain.Consultas;

namespace MedFacil.Application.Agendamento;

public abstract class AlteracaoConsultaUseCaseAbstractClass(IConsultaRepository consultas)
{
    public async Task<ConsultaOutput> Executar(Guid consultaId)
    {
        var consulta = await consultas.ObterOuFalhar(consultaId);
        Alterar(consulta);
        await consultas.Atualizar(consulta);
        return ConsultaOutput.De(consulta);
    }

    protected abstract void Alterar(Consulta consulta);
}
