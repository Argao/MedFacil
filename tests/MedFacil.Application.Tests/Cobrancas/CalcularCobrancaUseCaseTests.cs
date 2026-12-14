using MedFacil.Application.Cobrancas;
using MedFacil.Domain.Cobrancas;
using MedFacil.Domain.Convenios;

namespace MedFacil.Application.Tests.Cobrancas;

public class CalcularCobrancaUseCaseTests
{
    private readonly CenarioCobranca _cenario = new();

    [Fact]
    public async Task CA01_DevolveValorERegra()
    {
        var consulta = _cenario.ConsultaRealizadaDe(_cenario.PacienteSemConvenio);

        var cobranca = await new CalcularCobrancaUseCase(_cenario.Cobranca).Executar(new CobrancaInput(consulta.Id, false));

        Assert.Equal(new CobrancaOutput(300m, RegraCobranca.Particular), cobranca);
    }

    [Fact]
    public async Task CA06_ConvenioSemCarteirinhaEhRecusado()
    {
        var consulta = _cenario.ConsultaRealizadaDe(_cenario.PacienteSemConvenio);

        await Assert.ThrowsAsync<ConvenioInvalidoException>(() =>
            new CalcularCobrancaUseCase(_cenario.Cobranca).Executar(new CobrancaInput(consulta.Id, PorConvenio: true)));
    }
}
