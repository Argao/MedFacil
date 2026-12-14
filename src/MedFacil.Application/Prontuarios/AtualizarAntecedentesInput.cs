namespace MedFacil.Application.Prontuarios;

public sealed record AtualizarAntecedentesInput(Guid PacienteId, AntecedentesInput Antecedentes);
