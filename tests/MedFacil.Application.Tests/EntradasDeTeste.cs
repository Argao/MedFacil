using MedFacil.Application.Medicos;
using MedFacil.Application.Pacientes;

namespace MedFacil.Application.Tests;

public static class EntradasDeTeste
{
    public static PacienteInput Paciente(string nome) => new()
    {
        Nome = nome,
        Cpf = "529.982.247-25",
        Telefone = "(11) 98765-4321",
        Email = null,
        Carteirinha = null,
    };

    public static MedicoInput Medico() => new()
    {
        Nome = "Dra. Fernanda Reis",
        Especialidade = "Dermatologia",
        DuracaoConsultaMinutos = 20,
        ValorConsulta = 280m,
        Horarios = [new HorarioAtendimentoInput { DiaSemana = DayOfWeek.Monday, Inicio = new TimeOnly(8, 0), Fim = new TimeOnly(12, 0) }],
    };
}
