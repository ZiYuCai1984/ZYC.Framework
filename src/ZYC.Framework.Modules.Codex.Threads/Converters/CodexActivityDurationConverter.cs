using System.Globalization;
using ZYC.Framework.Core.Converters;

namespace ZYC.Framework.Modules.Codex.Threads.Converters;

internal class CodexActivityDurationConverter : ConverterBase
{
    public override object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not long milliseconds || milliseconds < 0 || milliseconds > TimeSpan.MaxValue.TotalMilliseconds)
        {
            return "Worked";
        }

        var duration = TimeSpan.FromMilliseconds(milliseconds);
        var parts = new List<string>();
        if (duration.Days > 0)
        {
            parts.Add($"{duration.Days}d");
        }

        if (duration.Hours > 0)
        {
            parts.Add($"{duration.Hours}h");
        }

        if (duration.Minutes > 0)
        {
            parts.Add($"{duration.Minutes}m");
        }

        if (duration.Seconds > 0 || parts.Count == 0)
        {
            parts.Add($"{duration.Seconds}s");
        }

        return $"Worked for {string.Join(" ", parts)}";
    }
}
