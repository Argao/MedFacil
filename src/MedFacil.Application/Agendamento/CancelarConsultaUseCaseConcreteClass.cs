using MedFacil.Domain.Common;
using MedFacil.Domain.Consultas;

namespace MedFacil.Application.Agendamento;

public sealed class CancelarConsultaUseCaseConcreteClass(IConsultaRepository consultas, TimeProvider relogio)
    : AlteracaoConsultaUseCaseAbstractClass(consultas)
{
    protected override void Alterar(Consulta consulta) => consulta.Cancelar(relogio.AgoraLocal());
}
