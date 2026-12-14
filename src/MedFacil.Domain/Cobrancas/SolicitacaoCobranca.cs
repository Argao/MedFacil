using MedFacil.Domain.Consultas;

namespace MedFacil.Domain.Cobrancas;

public sealed record SolicitacaoCobranca(Consulta Consulta, bool PorConvenio);
