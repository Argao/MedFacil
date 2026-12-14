using MedFacil.Domain.Common;

namespace MedFacil.Domain.Consultas;

public sealed class AgendamentoNoPassadoException(DateTime inicio)
    : DomainException($"Não é possível agendar ou remarcar para {inicio:dd/MM/yyyy HH:mm}, que já passou.");
