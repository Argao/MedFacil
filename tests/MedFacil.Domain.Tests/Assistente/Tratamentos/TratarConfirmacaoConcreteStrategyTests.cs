using MedFacil.Domain.Assistente;
using MedFacil.Domain.Assistente.Etapas;
using MedFacil.Domain.Assistente.IA;
using MedFacil.Domain.Assistente.Tratamentos;
using MedFacil.Domain.Consultas.Situacoes;

using MedFacil.Domain.Tests.Fakes;

namespace MedFacil.Domain.Tests.Assistente.Tratamentos;

public class TratarConfirmacaoConcreteStrategyTests
{
    private readonly CenarioAssistente _cenario = new();

    [Fact]
    public async Task CA01_ConfirmaRespondeEEncerra()
    {
        var consulta = _cenario.Consulta(builder => builder);
        var conversa = _cenario.ConversaSobre(consulta);

        await new TratarConfirmacaoConcreteStrategy(_cenario.Comandos)
            .Tratar(_cenario.Atendimento(conversa, new InterpretacaoMensagem(IntencaoPaciente.Confirmar, null)));

        Assert.Same(SituacoesConsulta.Confirmada, consulta.Situacao);
        Assert.Same(EtapasConversa.Encerrada, conversa.Etapa);
        Assert.Equal(TipoAcao.Confirmacao, Assert.Single(conversa.Acoes).Tipo);
        var resposta = Assert.Single(conversa.Mensagens);
        Assert.Equal(AutorMensagem.Assistente, resposta.Autor);
        Assert.Contains("07/12/2026 às 09:00", resposta.Texto);
    }
}
