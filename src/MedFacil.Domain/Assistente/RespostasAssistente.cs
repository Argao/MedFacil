using System.Globalization;

namespace MedFacil.Domain.Assistente;

public static class RespostasAssistente
{
    public static string Confirmada(DateTime inicio) => $"Consulta confirmada para {DataHora(inicio)}. Até lá!";

    public static string Cancelada(DateTime inicio) => $"Consulta de {DataHora(inicio)} cancelada.";

    public static string Remarcada(DateTime inicio) => $"Consulta remarcada para {DataHora(inicio)}.";

    public static string HorariosOferecidos(IEnumerable<HorarioOferecido> horarios) =>
        "Estes são os horários livres. Responda com o número do que preferir: "
        + string.Join("; ", horarios.Select(horario => $"{horario.Numero}) {DataHora(horario.Inicio)}"))
        + ".";

    public static string DataHora(DateTime inicio) =>
        inicio.ToString("dd/MM/yyyy 'às' HH:mm", CultureInfo.InvariantCulture);
}
