namespace ZYC.Framework.Modules.Codex.Threads.Abstractions;

/// <summary>
///     The list of working directories and their threads, hosted by a Codex view.
/// </summary>
public interface ICodexThreadListView : IDisposable
{
    /// <summary>
    ///     Reloads the threads. Failures are reported by the list.
    /// </summary>
    Task RefreshAsync();
}