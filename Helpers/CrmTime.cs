using System.Globalization;

namespace RushMyBookings.Crm.Helpers;

public static class CrmTime
{
    private static readonly TimeZoneInfo Eastern = GetZone("America/New_York", "Eastern Standard Time");
    private static readonly TimeZoneInfo India = GetZone("Asia/Kolkata", "India Standard Time");

    private const int BusinessDayCutoffHour = 12;

    private static TimeZoneInfo GetZone(string ianaId, string windowsId)
    {
        try { return TimeZoneInfo.FindSystemTimeZoneById(ianaId); }
        catch (TimeZoneNotFoundException) { return TimeZoneInfo.FindSystemTimeZoneById(windowsId); }
        catch (InvalidTimeZoneException) { return TimeZoneInfo.FindSystemTimeZoneById(windowsId); }
    }

    public static DateTime Now() => TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, Eastern);

    public static DateTime NowIndia() => TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, India);

    public static string FormatBookingDate()
    {
        var now = NowIndia();
        var businessDay = now.Hour < BusinessDayCutoffHour ? now.Date.AddDays(-1) : now.Date;

        return businessDay.Add(now.TimeOfDay).ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
    }

    public static string FormatAckDate() =>
        Now().ToString("dd-MM-yyyy HH:mm:ss", CultureInfo.InvariantCulture);
}
