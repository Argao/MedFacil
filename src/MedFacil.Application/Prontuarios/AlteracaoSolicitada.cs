using MedFacil.Domain.Prontuarios;

namespace MedFacil.Application.Prontuarios;

public sealed record AlteracaoSolicitada<TEntrada>(TEntrada Entrada, OperacaoAtendimento Operacao);
