using ZYC.Framework.Abstractions;

namespace ZYC.Framework.Modules.Codex.Threads.Abstractions;

#pragma warning disable CS1591

public static class CodexThreadsModuleConstants
{

    public const string Host = "codex";


    //TODO-zyc CreateThreadUri, There might be a dependency issue here.
    /// <summary>Opens or focuses the tab for an existing thread.</summary>
    public static Uri CreateThreadUri(string threadId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(threadId);
        return UriTools.CreateAppUri(Host, "/thread/" + Uri.EscapeDataString(threadId));
    }
}