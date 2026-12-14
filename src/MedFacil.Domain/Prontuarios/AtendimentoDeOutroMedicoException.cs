using MedFacil.Domain.Common;

namespace MedFacil.Domain.Prontuarios;

public sealed class AtendimentoDeOutroMedicoException(Guid consultaId)
    : DomainException($"O atendimento da consulta {consultaId} foi registrado por outro médico e só ele pode alterá-lo.");
