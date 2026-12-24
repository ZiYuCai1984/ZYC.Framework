namespace ZYC.Framework.Modules.Codex;

/// <summary>
///     The codex app-server connection closed. The message is the tail of its stderr when there is one.
/// </summary>
internal class CodexConnectionClosedException : Exception
{
    public CodexConnectionClosedException(string? message = null, Exception? innerException = null)
        : base(string.IsNullOrWhiteSpace(message) ? "The codex app-server connection is closed." : message,
            innerException)
    {
    }
}
