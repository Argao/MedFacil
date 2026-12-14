using MedFacil.Domain.Common;
using MedFacil.Domain.Medicos;

namespace MedFacil.Domain.Tests.Fakes;

public static class MedicoDeTeste
{
    private static readonly DayOfWeek[] DiasUteis =
        [DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday];

    public static DadosMedico Dados() => new()
    {
        Nome = "Dra. Ana Souza",
        Especialidade = "Clínica geral",
        DuracaoConsulta = TimeSpan.FromMinutes(30),
        ValorConsulta = Dinheiro.Criar(300m),
        Horarios = ExpedientePadrao(),
    };

    public static Medico ComExpedientePadrao() => Medico.Cadastrar(Dados());

    public static Medico ComHorarios(params HorarioAtendimento[] horarios) =>
        Medico.Cadastrar(Dados() with { Horarios = horarios });

    private static HorarioAtendimento[] ExpedientePadrao() =>
        DiasUteis.SelectMany(dia => new[] { HorarioAtendimento.Criar(dia, Manha()), HorarioAtendimento.Criar(dia, Tarde()) })
            .ToArray();

    private static FaixaHorario Manha() => FaixaHorario.Criar(new TimeOnly(8, 0), new TimeOnly(12, 0));

    private static FaixaHorario Tarde() => FaixaHorario.Criar(new TimeOnly(14, 0), new TimeOnly(18, 0));
}
