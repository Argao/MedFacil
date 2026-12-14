using MedFacil.Domain.Common;
using MedFacil.Domain.Consultas;

namespace MedFacil.Domain.Medicos;

public sealed class Medico
{
    private readonly List<HorarioAtendimento> _horariosAtendimento = [];

    public Guid Id { get; private set; }

    public string Nome { get; private set; } = string.Empty;

    public string Especialidade { get; private set; } = string.Empty;

    public TimeSpan DuracaoConsulta { get; private set; }

    public Dinheiro ValorConsulta { get; private set; } = Dinheiro.Zero;

    public IReadOnlyCollection<HorarioAtendimento> HorariosAtendimento => _horariosAtendimento.AsReadOnly();

    private Medico()
    {
    }

    public static Medico Cadastrar(DadosMedico dados)
    {
        var medico = new Medico { Id = Guid.NewGuid() };
        medico.Atualizar(dados);
        return medico;
    }

    public void Atualizar(DadosMedico dados)
    {
        GarantirQueSaoValidos(dados);
        Nome = dados.Nome.Trim();
        Especialidade = dados.Especialidade.Trim();
        DuracaoConsulta = dados.DuracaoConsulta;
        ValorConsulta = dados.ValorConsulta;
        _horariosAtendimento.Clear();
        _horariosAtendimento.AddRange(dados.Horarios);
    }

    public PeriodoConsulta PeriodoComecandoEm(DateTime inicio) => PeriodoConsulta.Criar(inicio, DuracaoConsulta);

    public IEnumerable<DateTime> IniciosPossiveisNo(DateOnly dia) =>
        _horariosAtendimento
            .Where(horario => horario.DiaSemana == dia.DayOfWeek)
            .SelectMany(horario => horario.Faixa.IniciosCom(DuracaoConsulta))
            .Select(inicio => dia.ToDateTime(inicio))
            .Order();

    public void GarantirQueAtendeNo(PeriodoConsulta periodo)
    {
        if (!_horariosAtendimento.Any(horario => horario.Contem(periodo)))
            throw new ForaDoHorarioAtendimentoException(periodo);
    }

    private static void GarantirQueSaoValidos(DadosMedico dados)
    {
        if (string.IsNullOrWhiteSpace(dados.Nome))
            throw new MedicoInvalidoException("O nome do médico é obrigatório.");
        if (string.IsNullOrWhiteSpace(dados.Especialidade))
            throw new MedicoInvalidoException("A especialidade do médico é obrigatória.");
        if (dados.DuracaoConsulta <= TimeSpan.Zero)
            throw new MedicoInvalidoException("A duração da consulta precisa ser positiva.");
        if (dados.Horarios.Count == 0)
            throw new MedicoInvalidoException("O médico precisa de pelo menos um horário de atendimento.");
    }
}
