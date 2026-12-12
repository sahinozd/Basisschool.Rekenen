using System.Text.RegularExpressions;

namespace BasisschoolRekenen_WinUI;

public static class ClockWords
{
    private static readonly IReadOnlyDictionary<string, (int Hour, int Minute)> Times = BuildTimes();

    private static IReadOnlyDictionary<string, (int Hour, int Minute)> BuildTimes()
    {
        var times = new Dictionary<string, (int Hour, int Minute)>(StringComparer.OrdinalIgnoreCase);
        for (var hour = 1; hour <= 12; hour++)
        {
            for (var minute = 0; minute < 60; minute++)
            {
                times.Add(Describe(hour, minute, false), (hour, minute));
                times.Add(Describe(hour, minute, true), (hour, minute));
            }
        }

        return times;
    }

    /// <summary>
    /// Describes a time in Dutch or English, as it would be spoken on a twelve hour clock.
    /// </summary>
    /// <param name="hour">The hour, from 1 through 12.</param>
    /// <param name="minute">The minute, from 0 through 59.</param>
    /// <param name="english">Whether to use English instead of Dutch.</param>
    /// <returns>The time written as it is spoken.</returns>
    public static string Describe(int hour, int minute, bool english)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(hour, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(hour, 12);
        ArgumentOutOfRangeException.ThrowIfNegative(minute);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(minute, 59);

        var next = hour % 12 + 1;
        if (english)
        {
            return minute switch
            {
                0 => $"{hour} o'clock",
                15 => $"quarter past {hour}",
                30 => $"half past {hour}",
                45 => $"quarter to {next}",
                < 30 => $"{minute} past {hour}",
                _ => $"{60 - minute} to {next}"
            };
        }

        return minute switch
        {
            0 => $"{hour} uur",
            15 => $"kwart over {hour}",
            30 => $"half {next}",
            45 => $"kwart voor {next}",
            < 15 => $"{minute} over {hour}",
            < 30 => $"{30 - minute} voor half {next}",
            < 45 => $"{minute - 30} over half {next}",
            _ => $"{60 - minute} voor {next}"
        };
    }

    /// <summary>
    /// Checks whether a spoken time matches the given hour and minute.
    /// </summary>
    /// <param name="text">The spoken time in Dutch or English.</param>
    /// <param name="hour">The expected hour on a twelve hour clock.</param>
    /// <param name="minute">The expected minute.</param>
    /// <returns>True when the spoken time matches both values, otherwise false.</returns>
    public static bool Matches(string text, int hour, int minute)
    {
        return TryRead(text, out var actualHour, out var actualMinute) &&
               actualHour == hour && actualMinute == minute;
    }

    /// <summary>
    /// Reads a Dutch or English spoken time and returns its hour and minute.
    /// </summary>
    /// <param name="text">The spoken time to read.</param>
    /// <param name="hour">The hour found, or zero when the text is not recognised.</param>
    /// <param name="minute">The minute found, or zero when the text is not recognised.</param>
    /// <returns>True when the text is a recognised spoken time, otherwise false.</returns>
    public static bool TryRead(string text, out int hour, out int minute)
    {
        var normalized = string.Join(" ", text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
        if (Times.TryGetValue(normalized, out var time))
        {
            (hour, minute) = time;
            return true;
        }

        hour = minute = 0;
        return false;
    }

    /// <summary>Reads a 24-hour time written with hours and minutes.</summary>
    public static bool TryReadDigital(string text, out int hour, out int minute)
    {
        hour = minute = 0;
        var match = Regex.Match(text.Trim(), @"^(\d{1,2}):(\d{2})$");
        return match.Success && int.TryParse(match.Groups[1].Value, out hour) &&
               int.TryParse(match.Groups[2].Value, out minute) && hour <= 23 && minute <= 59;
    }
}
