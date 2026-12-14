using MedFacil.Domain.Pacientes;

namespace MedFacil.Domain.Notificacoes;

public sealed record Notificacao(Contato Destinatario, string Texto);
