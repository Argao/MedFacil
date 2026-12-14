using Microsoft.Extensions.Time.Testing;

namespace MedFacil.Domain.Tests.Fakes;

public static class RelogioDeTeste
{
    public static readonly DateTime SextaAsOito = new(2026, 12, 4, 8, 0, 0);

    public static FakeTimeProvider Em(DateTime agora) => new(new DateTimeOffset(agora, TimeSpan.Zero));

    public static FakeTimeProvider NaSextaAsOito() => Em(SextaAsOito);
}
