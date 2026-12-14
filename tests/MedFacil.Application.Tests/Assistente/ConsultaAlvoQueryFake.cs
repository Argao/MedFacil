using MedFacil.Application.Assistente;

namespace MedFacil.Application.Tests.Assistente;

public sealed class ConsultaAlvoQueryFake(ConsultaAlvo? alvo) : IConsultaAlvoQuery
{
    public Task<ConsultaAlvo?> ProximaDoTelefone(TelefoneEmData busca) => Task.FromResult(alvo);
}
