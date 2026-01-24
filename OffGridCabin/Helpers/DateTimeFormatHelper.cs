using System.Globalization;

namespace OffGridCabin.Helpers;

public static class DateTimeFormatHelper
{
    private static readonly TimeZoneInfo Central = TimeZoneInfo.FindSystemTimeZoneById("America/Chicago");
    private const string DisplayFormat = "MM/dd/yyyy h:mm tt";

    /// <summary>
    /// Formats a DateTime for display. Converts from UTC to Central when applicable, then formats as mm/dd/yyyy h:mm tt.
    /// </summary>
    public static string FormatForDisplay(DateTime dt)
    {
        var toFormat = dt.Kind == DateTimeKind.Utc
            ? TimeZoneInfo.ConvertTimeFromUtc(dt, Central)
            : dt;
        return toFormat.ToString(DisplayFormat, CultureInfo.InvariantCulture);
    }
}
