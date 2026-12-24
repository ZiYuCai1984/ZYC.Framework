using System.Globalization;

namespace ZYC.Framework.Modules.Codex.Threads.Abstractions;

/// <summary>
///     The thread data shown in lists and titles.
/// </summary>
/// <param name="Id">The thread id.</param>
/// <param name="Title">The title from <see cref="GetTitle" />.</param>
/// <param name="WorkingDirectory">The working directory from <see cref="NormalizeDirectory" />.</param>
/// <param name="UpdatedAt">The local time of the last update.</param>
public record CodexThreadSummary(string Id, string Title, string WorkingDirectory, DateTime UpdatedAt)
{
    /// <summary>
    ///     Gets <see cref="UpdatedAt" /> as short text: the time for today, the month and day for this year, otherwise the
    ///     full date.
    /// </summary>
    public string Updated
    {
        get
        {
            var today = DateTime.Today;
            var format = UpdatedAt.Date == today ? "HH:mm" : UpdatedAt.Year == today.Year ? "MMM d" : "yyyy-MM-dd";
            return UpdatedAt.ToString(format, CultureInfo.InvariantCulture);
        }
    }

    /// <summary>
    ///     Creates a summary from a protocol thread.
    /// </summary>
    /// <param name="thread">The thread reported by the server.</param>
    /// <returns>The summary.</returns>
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

    /// <summary>
    ///     Removes the extended-length prefix (<c>\\?\</c> or <c>\\?\UNC\</c>) and the trailing separator, so equal
    ///     directories compare equal.
    /// </summary>
    /// <param name="directory">The directory path.</param>
    /// <returns>The normalized path.</returns>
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
