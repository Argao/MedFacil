using MedFacil.Application.Assistente;
using MedFacil.Domain.Assistente;
using MedFacil.Domain.Common;
using MedFacil.Domain.Tests.Fakes;

namespace MedFacil.Application.Tests.Assistente;

public class ConversasDaSecretariaUseCasesTests
{
    private readonly CenarioAssistente _cenario = new();

    [Fact]
    public async Task CA12_FiltraPorEtapa()
    {
        var encaminhada = _cenario.ConversaSobre(_cenario.Consulta(builder => builder));
        encaminhada.ReceberMensagem("talvez", CenarioAssistente.SextaAsOito);
        encaminhada.Encaminhar("Mensagem não compreendida.", CenarioAssistente.SextaAsOito);
        var encerrada = _cenario.ConversaSobre(_cenario.Consulta(builder => builder.ComInicio(CenarioAssistente.TercaAsDez)));
        encerrada.Concluir(new AcaoAssistente { Tipo = TipoAcao.Confirmacao, ExecutadaEm = CenarioAssistente.SextaAsOito }, "Ok");

        var listadas = await new ListarConversasUseCase(new ConversaQueryFake(encaminhada, encerrada))
            .Executar(new FiltroConversas("Encaminhada"));

        var listada = Assert.Single(listadas);
        Assert.Equal((encaminhada.Id, "Mensagem não compreendida."), (listada.Id, listada.MotivoEncaminhamento));
        Assert.Equal("talvez", Assert.Single(listada.Mensagens).Texto);
        Assert.Equal(nameof(TipoAcao.Encaminhamento), Assert.Single(listada.Acoes).Tipo);
    }

    [Fact]
    public async Task ObterConversaInexistenteLancaEntidadeNaoEncontrada() =>
        await Assert.ThrowsAsync<EntidadeNaoEncontradaException>(() =>
            new ObterConversaUseCase(new ConversaQueryFake()).Executar(Guid.NewGuid()));

    [Fact]
    public async Task CA17_AlertasDevolvemOQueAQueryRetorna()
    {
        var faltas = new HistoricoFaltasQueryFake(temHistorico: true);
        faltas.Alertas.Add(new AlertaFaltasOutput { PacienteId = Guid.NewGuid(), PacienteNome = "Elisa Rocha", Faltas = 2 });

        var alertas = await new ListarAlertasFaltasUseCase(faltas).Executar();

        Assert.Equal("Elisa Rocha", Assert.Single(alertas).PacienteNome);
    }
}
