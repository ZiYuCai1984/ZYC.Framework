namespace ZYC.Framework.Modules.Codex.Abstractions.Event;

/// <summary>
///     Published when the current codex app-server connection closes outside shutdown.
///     Threads must be resumed before they accept turns again.
/// </summary>
public class CodexSessionDisconnectedEvent
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="CodexSessionDisconnectedEvent" /> class.
    /// </summary>
    /// <param name="exception">The closing exception, or <see langword="null" /> when a pending request received it.</param>
    public CodexSessionDisconnectedEvent(Exception? exception)
    {
        Exception = exception;
    }

    /// <summary>
    ///     Gets the closing exception, or <see langword="null" /> when a pending request already received it.
    /// </summary>
    public Exception? Exception { get; }
}
