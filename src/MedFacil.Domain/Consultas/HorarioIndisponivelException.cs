using MedFacil.Domain.Common;

namespace MedFacil.Domain.Consultas;

public sealed class HorarioIndisponivelException(PeriodoConsulta periodo)
    : DomainException(
        $"O médico já tem consulta em {periodo.Inicio:dd/MM/yyyy} entre {periodo.Inicio:HH:mm} e {periodo.Fim:HH:mm}.");
