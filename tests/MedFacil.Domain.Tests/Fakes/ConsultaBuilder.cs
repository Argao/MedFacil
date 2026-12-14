using MedFacil.Domain.Consultas;

namespace MedFacil.Domain.Tests.Fakes;

public sealed class ConsultaBuilder
{
    public static readonly DateTime SegundaAsNove = new(2026, 12, 7, 9, 0, 0);

    private readonly List<Action<Consulta>> _transicoes = [];

    private Guid _pacienteId = Guid.NewGuid();

    private Guid _medicoId = Guid.NewGuid();

    private DateTime _inicio = SegundaAsNove;

    private Consulta? _origem;

    public ConsultaBuilder DoPaciente(Guid pacienteId)
    {
        _pacienteId = pacienteId;
        return this;
    }

    public ConsultaBuilder DoMedico(Guid medicoId)
    {
        _medicoId = medicoId;
        return this;
    }

    public ConsultaBuilder ComInicio(DateTime inicio)
    {
        _inicio = inicio;
        return this;
    }

    public ConsultaBuilder RetornoDe(Consulta origem)
    {
        _origem = origem;
        _pacienteId = origem.PacienteId;
        _medicoId = origem.MedicoId;
        return this;
    }

    public ConsultaBuilder Confirmada() => ComTransicao(consulta => consulta.Confirmar());

    public ConsultaBuilder Realizada() => Confirmada().ComTransicao(consulta => consulta.Realizar(consulta.MedicoId));

    public ConsultaBuilder Cancelada() => ComTransicao(consulta => consulta.Cancelar(DateTime.MinValue));

    public ConsultaBuilder ComFalta() => ComTransicao(consulta => consulta.RegistrarFalta());

    public Consulta Criar()
    {
        var consulta = Agendar(PeriodoConsulta.Criar(_inicio, TimeSpan.FromMinutes(30)));
        _transicoes.ForEach(transicao => transicao(consulta));
        return consulta;
    }

    private Consulta Agendar(PeriodoConsulta periodo) =>
        _origem is null
            ? Consulta.AgendarPrimeiraConsulta(Dados(TipoConsulta.PrimeiraConsulta), periodo)
            : _origem.AgendarRetorno(Dados(TipoConsulta.Retorno), periodo);

    private DadosAgendamento Dados(TipoConsulta tipo) => new()
    {
        PacienteId = _pacienteId,
        MedicoId = _medicoId,
        Inicio = _inicio,
        Tipo = tipo,
        ConsultaOrigemId = _origem?.Id,
    };

    private ConsultaBuilder ComTransicao(Action<Consulta> transicao)
    {
        _transicoes.Add(transicao);
        return this;
    }
}
