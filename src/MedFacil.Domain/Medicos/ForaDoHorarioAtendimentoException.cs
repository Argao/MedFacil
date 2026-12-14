using MedFacil.Domain.Common;
using MedFacil.Domain.Consultas;

namespace MedFacil.Domain.Medicos;

public sealed class ForaDoHorarioAtendimentoException(PeriodoConsulta periodo)
    : DomainException(
        $"O médico não atende em {periodo.Inicio:dd/MM/yyyy} das {periodo.Inicio:HH:mm} às {periodo.Fim:HH:mm}.");
