using System.Globalization;

namespace ZYC.Framework.Modules.Codex.Threads.Abstractions;

public record CodexThreadSummary(string Id, string Title, string WorkingDirectory, DateTime UpdatedAt)
{
    public string Updated
    {
        get
        {
            var today = DateTime.Today;
            var format = UpdatedAt.Date == today ? "HH:mm" : UpdatedAt.Year == today.Year ? "MMM d" : "yyyy-MM-dd";
            return UpdatedAt.ToString(format, CultureInfo.InvariantCulture);
        }
    }

    public static CodexThreadSummary FromThread(ZYC.Codex.Protocol.Thread thread)
    {
        var name = thread.Name.IsSpecified ? thread.Name.Value : null;
        var title = string.IsNullOrWhiteSpace(name) ? thread.Preview : name;
        title = string.IsNullOrWhiteSpace(title) ? thread.Id : title.Trim().Split(['\r', '\n'], 2)[0];
        return new CodexThreadSummary(thread.Id, title, NormalizeDirectory(thread.Cwd),
            DateTimeOffset.FromUnixTimeSeconds(thread.UpdatedAt).LocalDateTime);
    }

    public static string NormalizeDirectory(string directory)
    {
        if (directory.StartsWith(@"\\?\UNC\", StringComparison.OrdinalIgnoreCase))
        {
            directory = @"\\" + directory[8..];
        }
        else if (directory.StartsWith(@"\\?\", StringComparison.Ordinal))
        {
            directory = directory[4..];
        }

        return Path.TrimEndingDirectorySeparator(directory);
    }
}
