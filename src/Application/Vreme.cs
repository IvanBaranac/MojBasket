namespace Application;

public static class Vreme
{
    private static readonly TimeZoneInfo? Zona = NadjiZonu();

    public static DateTime UtcULokalno(DateTime utc)
    {
        utc = DateTime.SpecifyKind(utc, DateTimeKind.Utc);
        if (Zona is not null) return TimeZoneInfo.ConvertTimeFromUtc(utc, Zona);
        return utc.AddHours(JeLjetnoVreme(utc) ? 2 : 1);
    }

    public static DateTime LokalnoSada(TimeProvider time) => UtcULokalno(time.GetUtcNow().UtcDateTime);

    private static TimeZoneInfo? NadjiZonu()
    {
        foreach (var id in new[] { "Europe/Sarajevo", "Europe/Belgrade", "Central European Standard Time" })
        {
            try { return TimeZoneInfo.FindSystemTimeZoneById(id); }
            catch (TimeZoneNotFoundException) { }
            catch (InvalidTimeZoneException) { }
        }
        return null;
    }

    private static bool JeLjetnoVreme(DateTime utc)
    {
        var pocetak = PoslednjaNedelja(utc.Year, 3).AddHours(1);
        var kraj = PoslednjaNedelja(utc.Year, 10).AddHours(1);
        return utc >= pocetak && utc < kraj;
    }

    private static DateTime PoslednjaNedelja(int godina, int mesec)
    {
        var d = new DateTime(godina, mesec, DateTime.DaysInMonth(godina, mesec), 0, 0, 0, DateTimeKind.Utc);
        while (d.DayOfWeek != DayOfWeek.Sunday) d = d.AddDays(-1);
        return d;
    }
}
