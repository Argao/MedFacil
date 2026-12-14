using MedFacil.Domain.Common.Eventos;
using MedFacil.Domain.Consultas.Eventos;
using MedFacil.Domain.Consultas.Situacoes;

namespace MedFacil.Domain.Consultas;

public sealed class Consulta : AgregadoRaizSubject
{
    private static readonly TimeSpan AntecedenciaMinima = TimeSpan.FromHours(24);

    public Guid Id { get; private set; }

    public Guid PacienteId { get; private set; }

    public Guid MedicoId { get; private set; }

    public PeriodoConsulta Periodo { get; private set; } = null!;

    public TipoConsulta Tipo { get; private set; }

    public Guid? ConsultaOrigemId { get; private set; }

    public SituacaoConsultaState Situacao { get; private set; } = SituacoesConsulta.Agendada;

    private Consulta()
    {
    }

    private Consulta(DadosAgendamento dados, PeriodoConsulta periodo)
    {
        Id = Guid.NewGuid();
        PacienteId = dados.PacienteId;
        MedicoId = dados.MedicoId;
        Periodo = periodo;
        Registrar(new ConsultaAgendada(Id, periodo.Inicio));
    }

    internal static Consulta AgendarPrimeiraConsulta(DadosAgendamento dados, PeriodoConsulta periodo) =>
        new(dados, periodo) { Tipo = TipoConsulta.PrimeiraConsulta };

    internal Consulta AgendarRetorno(DadosAgendamento dados, PeriodoConsulta periodo)
    {
        Situacao.GarantirQuePodeOriginarRetorno();
        GarantirQueEhDoPaciente(dados.PacienteId);
        return new Consulta(dados, periodo) { Tipo = TipoConsulta.Retorno, ConsultaOrigemId = Id };
    }

    public void Confirmar() => Situacao = Situacao.Confirmar();

    public void Realizar(Guid medicoId)
    {
        GarantirQueEhDoMedico(medicoId);
        Situacao = Situacao.Realizar();
    }

    public void GarantirQueEhDoMedico(Guid medicoId)
    {
        if (medicoId != MedicoId)
            throw new ConsultaDeOutroMedicoException(Id);
    }

    public void DesfazerConfirmacao() => Situacao = Situacao.DesfazerConfirmacao();

    public void RegistrarFalta()
    {
        Situacao = Situacao.RegistrarFalta();
        Registrar(new FaltaRegistrada(Id, PacienteId));
    }

    public void Cancelar(DateTime agora)
    {
        if (ForaDaAntecedenciaMinima(agora))
        {
            RegistrarFalta();
            return;
        }

        Situacao = Situacao.Cancelar();
        Registrar(new ConsultaCancelada(Id));
    }

    public void Remarcar(PeriodoConsulta novoPeriodo, DateTime agora)
    {
        novoPeriodo.GarantirQueNaoEstaNoPassado(agora);
        if (ForaDaAntecedenciaMinima(agora))
        {
            RegistrarFalta();
            return;
        }

        Situacao = Situacao.Remarcar();
        Periodo = novoPeriodo;
        Registrar(new ConsultaRemarcada(Id, novoPeriodo.Inicio));
    }

    public bool AlteracaoViraFalta(DateTime agora) => ForaDaAntecedenciaMinima(agora);

    public bool ConflitaCom(PeriodoConsulta periodo) => Situacao.OcupaHorario && Periodo.SobrepoeA(periodo);

    private bool ForaDaAntecedenciaMinima(DateTime agora) => Periodo.AntecedenciaEm(agora) < AntecedenciaMinima;

    private void GarantirQueEhDoPaciente(Guid pacienteId)
    {
        if (pacienteId != PacienteId)
            throw new RetornoInvalidoException("A consulta de origem é de outro paciente.");
    }
}
