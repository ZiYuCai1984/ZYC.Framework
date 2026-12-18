using ZYC.Framework.Abstractions;

namespace ZYC.Framework.Modules.Codex.Abstractions;

#pragma warning disable CS1591

public static class CodexModuleConstants
{
    public const string Host = "codex";

    public const string Title = "Codex";

    public const string Icon = Base64IconResources.ChatGPT;

    public const string WorkingDirectoryQueryName = "cwd";

    /// <summary>Opens the working directory and thread list.</summary>
    public static Uri Uri => UriTools.CreateAppUri(Host);

    /// <summary>Opens the home page with the working directory selected for a new thread.</summary>
    public static Uri CreateNewThreadUri(string workingDirectory)
    {
        return UriTools.CreateAppUri(Host, "",
            $"{WorkingDirectoryQueryName}={System.Uri.EscapeDataString(workingDirectory)}");
    }
}