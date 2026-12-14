namespace MedFacil.Domain.Common;

public static class TimeProviderExtensions
{
    public static DateTime AgoraLocal(this TimeProvider relogio) => relogio.GetLocalNow().DateTime;
}
