using MedFacil.Domain.Common;
using MedFacil.Domain.Pacientes;

namespace MedFacil.Domain.Consultas.Factories;

public sealed class PrimeiraConsultaFactoryConcreteCreator(TimeProvider relogio, IPacienteRepository pacientes)
    : ConsultaFactoryCreator(relogio)
{
    public override TipoConsulta Tipo => TipoConsulta.PrimeiraConsulta;

    protected override async Task<Consulta> CriarConsulta(DadosAgendamento dados, PeriodoConsulta periodo)
    {
        await GarantirPacienteCadastrado(dados.PacienteId);
        return Consulta.AgendarPrimeiraConsulta(dados, periodo);
    }

    private async Task GarantirPacienteCadastrado(Guid pacienteId)
    {
        if (!await pacientes.Existe(pacienteId))
            throw new EntidadeNaoEncontradaException("Paciente", pacienteId);
    }
}
