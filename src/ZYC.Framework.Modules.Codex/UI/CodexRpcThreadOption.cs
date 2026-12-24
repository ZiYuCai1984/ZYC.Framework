namespace ZYC.Framework.Modules.Codex.UI;

/// <summary>An entry of the RPC log's thread filter: every row, the rows that name no thread, or one thread.</summary>
/// <param name="Title">The text the filter shows.</param>
/// <param name="ThreadId">The thread, or null for <see cref="All" /> and <see cref="Session" />.</param>
/// <param name="IsSession">Keeps only the rows that name no thread, such as account and list requests.</param>
internal record CodexRpcThreadOption(string Title, string? ThreadId, bool IsSession = false)
{
    public static CodexRpcThreadOption All { get; } = new("All", null);

    public static CodexRpcThreadOption Session { get; } = new("Session", null, true);

    public bool Matches(string? threadId)
    {
        if (ThreadId != null)
        {
            return threadId == ThreadId;
        }

        return !IsSession || threadId == null;
    }
}
