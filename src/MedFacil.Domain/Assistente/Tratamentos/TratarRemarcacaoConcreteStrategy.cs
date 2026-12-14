using MedFacil.Domain.Assistente.IA;
using MedFacil.Domain.Consultas.Services;

namespace MedFacil.Domain.Assistente.Tratamentos;

public sealed class TratarRemarcacaoConcreteStrategy(IHorariosLivresService horariosLivres)
    : ITratamentoIntencaoStrategy
{
    public IntencaoPaciente Intencao => IntencaoPaciente.Remarcar;

    public async Task Tratar(AtendimentoMensagem atendimento)
    {
        var conversa = atendimento.Conversa;
        conversa.GarantirAntecedenciaParaAlterar(atendimento.Agora);
        var horarios = await horariosLivres.Proximos(Busca(atendimento));
        if (horarios.Count == 0)
            throw new SemHorariosLivresException();

        conversa.OferecerHorarios(horarios, atendimento.Agora);
        conversa.Responder(RespostasAssistente.HorariosOferecidos(conversa.HorariosOferecidos), atendimento.Agora);
    }

    private static BuscaHorarios Busca(AtendimentoMensagem atendimento) =>
        new(atendimento.Conversa.ResumoAtendido().MedicoId, atendimento.Agora)
        {
            ConsultaIgnoradaId = atendimento.Conversa.ConsultaId,
        };
}
