using MedFacil.Domain.Common;

namespace MedFacil.Domain.Assistente;

public sealed class ForaDoPrazoDaAssistenteException()
    : DomainException("A consulta é em menos de 24 horas: cancelar ou remarcar agora viraria falta, então a secretária vai atender.");
