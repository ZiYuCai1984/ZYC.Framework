namespace ZYC.Framework.Modules.Codex.Threads.Abstractions.Event;

/// <summary>
///     Published when the user asks for a new thread in a working directory.
/// </summary>
public class CodexNewThreadRequestedEvent
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="CodexNewThreadRequestedEvent" /> class.
    /// </summary>
    /// <param name="workingDirectory">The working directory of the new thread.</param>
    public CodexNewThreadRequestedEvent(string workingDirectory)
    {
        WorkingDirectory = workingDirectory;
    }

    /// <summary>
    ///     Gets the working directory of the new thread.
    /// </summary>
    public string WorkingDirectory { get; }
}
