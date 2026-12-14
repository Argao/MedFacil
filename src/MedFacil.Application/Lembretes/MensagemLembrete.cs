using System.Globalization;
using MedFacil.Domain.Notificacoes;
using MedFacil.Domain.Pacientes;

namespace MedFacil.Application.Lembretes;

public sealed record MensagemLembrete
{
    public required string PacienteNome { get; init; }

    public required string MedicoNome { get; init; }

    public required DateTime Inicio { get; init; }

    public required Contato? Contato { get; init; }

    public Notificacao ParaNotificacao(Contato destinatario) => new(destinatario, Texto());

    private string Texto() =>
        $"Olá, {PrimeiroNome()}! Lembrete da sua consulta com {MedicoNome} em {Formatar("dd/MM/yyyy")} às {Formatar("HH:mm")}.";

    private string PrimeiroNome() => PacienteNome.Split(' ', StringSplitOptions.RemoveEmptyEntries)[0];

    private string Formatar(string formato) => Inicio.ToString(formato, CultureInfo.InvariantCulture);
}
