using MedFacil.Domain.Assistente;

namespace MedFacil.Application.Assistente;

public sealed record ConversaOutput
{
    public required Guid Id { get; init; }

    public required string Telefone { get; init; }

    public required string Etapa { get; init; }

    public Guid? PacienteId { get; init; }

    public Guid? ConsultaId { get; init; }

    public string? PacienteNome { get; init; }

    public DateTime? InicioConsulta { get; init; }

    public string? MotivoEncaminhamento { get; init; }

    public required bool PacienteComHistoricoDeFaltas { get; init; }

    public required DateTime AbertaEm { get; init; }

    public required IReadOnlyList<MensagemOutput> Mensagens { get; init; }

    public required IReadOnlyList<HorarioOferecidoOutput> HorariosOferecidos { get; init; }

    public required IReadOnlyList<AcaoOutput> Acoes { get; init; }

    public static ConversaOutput De(ConversaAgendamento conversa) => new()
    {
        Id = conversa.Id,
        Telefone = conversa.Telefone,
        Etapa = conversa.Etapa.Nome,
        PacienteId = conversa.PacienteId,
        ConsultaId = conversa.ConsultaId,
        PacienteNome = conversa.Resumo?.PacienteNome,
        InicioConsulta = conversa.Resumo?.InicioConsulta,
        MotivoEncaminhamento = conversa.MotivoEncaminhamento,
        PacienteComHistoricoDeFaltas = conversa.PacienteComHistoricoDeFaltas,
        AbertaEm = conversa.AbertaEm,
        Mensagens = conversa.Mensagens.Select(mensagem => new MensagemOutput(mensagem.Autor.ToString(), mensagem.Texto) { Em = mensagem.Em }).ToList(),
        HorariosOferecidos = conversa.HorariosOferecidos.Select(horario => new HorarioOferecidoOutput(horario.Numero, horario.Inicio)).ToList(),
        Acoes = conversa.Acoes.Select(AcaoOutput.De).ToList(),
    };
}
