using MedFacil.Domain.Common;

namespace MedFacil.Domain.Consultas.Factories;

public abstract class ConsultaFactoryCreator(TimeProvider relogio)
{
    public abstract TipoConsulta Tipo { get; }

    public Task<Consulta> Criar(DadosAgendamento dados, PeriodoConsulta periodo)
    {
        periodo.GarantirQueNaoEstaNoPassado(relogio.AgoraLocal());
        return CriarConsulta(dados, periodo);
    }

    protected abstract Task<Consulta> CriarConsulta(DadosAgendamento dados, PeriodoConsulta periodo);
}
