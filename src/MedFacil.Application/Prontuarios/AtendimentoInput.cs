namespace MedFacil.Application.Prontuarios;

public sealed record AtendimentoInput(Guid ConsultaId, DadosClinicosInput Dados);
