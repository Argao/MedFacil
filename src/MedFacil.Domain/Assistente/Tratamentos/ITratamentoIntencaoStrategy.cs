using MedFacil.Domain.Assistente.IA;

namespace MedFacil.Domain.Assistente.Tratamentos;

public interface ITratamentoIntencaoStrategy
{
    IntencaoPaciente Intencao { get; }

    Task Tratar(AtendimentoMensagem atendimento);
}
