namespace MedFacil.Domain.Consultas.Factories;

public sealed class RetornoFactoryConcreteCreator(TimeProvider relogio, IConsultaRepository consultas) : ConsultaFactoryCreator(relogio)
{
    public override TipoConsulta Tipo => TipoConsulta.Retorno;

    protected override async Task<Consulta> CriarConsulta(DadosAgendamento dados, PeriodoConsulta periodo)
    {
        var origem = await ObterConsultaOrigem(dados.ConsultaOrigemId);
        return origem.AgendarRetorno(dados, periodo);
    }

    private async Task<Consulta> ObterConsultaOrigem(Guid? consultaOrigemId)
    {
        var id = consultaOrigemId
            ?? throw new RetornoInvalidoException("O retorno precisa indicar a consulta de origem.");
        return await consultas.ObterPorId(id)
            ?? throw new RetornoInvalidoException($"A consulta de origem {id} não existe.");
    }
}
