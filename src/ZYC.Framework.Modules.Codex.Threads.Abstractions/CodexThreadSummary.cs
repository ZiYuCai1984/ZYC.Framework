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
        return new CodexThreadSummary(thread.Id, GetTitle(thread.Id, name, thread.Preview),
            NormalizeDirectory(thread.Cwd), DateTimeOffset.FromUnixTimeSeconds(thread.UpdatedAt).LocalDateTime);
    }

    /// <summary>
    ///     Gets the title shown for a thread: the first line of its name, or of its preview when it has no name.
    /// </summary>
    /// <param name="id">The thread id, used when the thread has neither a name nor a preview.</param>
    /// <param name="name">The thread name, or <see langword="null" />.</param>
    /// <param name="preview">The thread preview, or <see langword="null" />.</param>
    /// <returns>The title.</returns>
    public static string GetTitle(string id, string? name, string? preview)
    {
        var title = string.IsNullOrWhiteSpace(name) ? preview : name;
        return string.IsNullOrWhiteSpace(title) ? id : title.Trim().Split(['\r', '\n'], 2)[0];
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
