using System.Globalization;

namespace RushMyBookings.Crm.Helpers;

// CRM booking dates are stored as US Eastern (same as old PHP panel).
public static class CrmTime
{
    private static readonly TimeZoneInfo Eastern = GetEastern();

    private static TimeZoneInfo GetEastern()
    {
        try { return TimeZoneInfo.FindSystemTimeZoneById("America/New_York"); }
        catch (TimeZoneNotFoundException) { return TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time"); }
        catch (InvalidTimeZoneException) { return TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time"); }
    }

    public static DateTime Now() => TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, Eastern);

    public static string FormatBookingDate() =>
        Now().ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);

    public static string FormatAckDate() =>
        Now().ToString("dd-MM-yyyy HH:mm:ss", CultureInfo.InvariantCulture);
}
