using MedFacil.Domain.Common;
using MedFacil.Domain.Consultas;

namespace MedFacil.Application.Agendamento;

public sealed class RealizarConsultaUseCaseConcreteClass(IConsultaRepository consultas, IUsuarioAtual usuarioAtual)
    : AlteracaoConsultaUseCaseAbstractClass(consultas)
{
    protected override void Alterar(Consulta consulta) => consulta.Realizar(usuarioAtual.MedicoId);
}
