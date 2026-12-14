using MedFacil.Infrastructure.ServicoIA;

namespace MedFacil.API.Tests.ServicoIA;

public class PromptInterpretacaoTests
{
    [Fact]
    public void CA11_TextoGeradoContemSoODoContexto() =>
        Assert.Equal(
            """
            Paciente: Carla Mendes
            Médico: Dra. Ana Souza
            Consulta: 07/12/2026 às 09:00
            Horários oferecidos: nenhum
            <mensagem_do_paciente>
            Confirmo
            </mensagem_do_paciente>
            """,
            PromptInterpretacao.Montar(ContextosDeTeste.Com("Confirmo")));

    [Fact]
    public void HorariosOferecidosSaoNumerados()
    {
        var contexto = ContextosDeTeste.Com("o segundo") with
        {
            HorariosOferecidos = [new DateTime(2026, 12, 8, 10, 0, 0), new DateTime(2026, 12, 8, 14, 30, 0)],
        };

        Assert.Contains("Horários oferecidos: 1) 08/12/2026 às 10:00; 2) 08/12/2026 às 14:30", PromptInterpretacao.Montar(contexto));
    }
}
