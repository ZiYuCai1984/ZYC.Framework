using ZYC.Framework.Abstractions;

namespace ZYC.Framework.Modules.Codex.Abstractions;

#pragma warning disable CS1591

public static class CodexModuleConstants
{
    public const string Host = "codex";

    public const string Title = "Codex";

    public const string Icon = Base64IconResources.ChatGPT;

    /// <summary>Opens the working directory and thread list.</summary>
    public static Uri Uri => UriTools.CreateAppUri(Host);

    /// <summary>Opens a new draft in the specified working directory.</summary>
    public static Uri CreateNewThreadUri(string workingDirectory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(workingDirectory);
        return UriTools.CreateAppUri(Host, "/new", "cwd=" + Uri.EscapeDataString(workingDirectory));
    }

    /// <summary>Opens or focuses the tab for an existing thread.</summary>
    public static Uri CreateThreadUri(string threadId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(threadId);
        return UriTools.CreateAppUri(Host, "/thread/" + Uri.EscapeDataString(threadId));
    }
}