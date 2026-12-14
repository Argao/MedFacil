namespace MedFacil.Application.Pacientes;

public sealed record AtualizarPacienteInput(Guid Id, PacienteInput Dados);
