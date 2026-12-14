using MedFacil.Domain.Common;

namespace MedFacil.Domain.Consultas;

public sealed class ConsultaDeOutroMedicoException(Guid consultaId)
    : DomainException($"A consulta {consultaId} é de outro médico.");
