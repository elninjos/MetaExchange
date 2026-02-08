using System.Globalization;

namespace Console.Infrastructure.Parsers;

public static class TimeParser
{
    public static DateTime ParseUnixTimestamp(string value)
    {
        var seconds = double.Parse(value, CultureInfo.InvariantCulture);
        var unixSeconds = (long)seconds;
        var milliseconds = (seconds - unixSeconds) * 1000;

        return DateTimeOffset.FromUnixTimeSeconds(unixSeconds).AddMilliseconds(milliseconds).UtcDateTime;
    }
}