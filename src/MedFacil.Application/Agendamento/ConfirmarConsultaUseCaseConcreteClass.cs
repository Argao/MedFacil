using MedFacil.Domain.Consultas;

namespace MedFacil.Application.Agendamento;

public sealed class ConfirmarConsultaUseCaseConcreteClass(IConsultaRepository consultas) : AlteracaoConsultaUseCaseAbstractClass(consultas)
{
    protected override void Alterar(Consulta consulta) => consulta.Confirmar();
}
