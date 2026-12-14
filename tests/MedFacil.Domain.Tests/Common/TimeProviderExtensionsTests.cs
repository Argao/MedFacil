using MedFacil.Domain.Common;
using Microsoft.Extensions.Time.Testing;

namespace MedFacil.Domain.Tests.Common;

public class TimeProviderExtensionsTests
{
    [Fact]
    public void AgoraLocalUsaOFusoHorarioDoRelogio()
    {
        var relogio = new FakeTimeProvider(new DateTimeOffset(2026, 12, 7, 12, 0, 0, TimeSpan.Zero));
        relogio.SetLocalTimeZone(TimeZoneInfo.CreateCustomTimeZone("UTC-3", TimeSpan.FromHours(-3), "UTC-3", "UTC-3"));

        Assert.Equal(new DateTime(2026, 12, 7, 9, 0, 0), relogio.AgoraLocal());
    }
}
