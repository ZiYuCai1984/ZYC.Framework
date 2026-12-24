namespace ZYC.Framework.Modules.Codex.Threads.Abstractions.Event;

/// <summary>
///     Published when a new thread has been started and its first message sent.
/// </summary>
public class CodexThreadStartedEvent
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="CodexThreadStartedEvent" /> class.
    /// </summary>
    /// <param name="threadId">The id of the new thread.</param>
    public CodexThreadStartedEvent(string threadId)
    {
        ThreadId = threadId;
    }

    /// <summary>
    ///     Gets the id of the new thread.
    /// </summary>
    public string ThreadId { get; }
}
