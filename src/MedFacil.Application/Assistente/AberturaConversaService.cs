using MedFacil.Domain.Assistente;

namespace MedFacil.Application.Assistente;

public sealed class AberturaConversaService(IConsultaAlvoQuery consultasAlvo, IHistoricoFaltasQuery historicoFaltas)
    : IAberturaConversaService
{
    public async Task<ConversaAgendamento> Abrir(MensagemRecebida mensagem)
    {
        var alvo = await consultasAlvo.ProximaDoTelefone(new TelefoneEmData(mensagem.Telefone, mensagem.RecebidaEm));
        return ConversaAgendamento.Abrir(new DadosAberturaConversa
        {
            Telefone = mensagem.Telefone,
            AbertaEm = mensagem.RecebidaEm,
            PacienteId = alvo?.PacienteId,
            ConsultaId = alvo?.ConsultaId,
            Resumo = alvo?.Resumo,
            PacienteComHistoricoDeFaltas = alvo is not null && await historicoFaltas.TemHistoricoDeFaltas(alvo.PacienteId),
        });
    }
}
