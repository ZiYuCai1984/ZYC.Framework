using ZYC.Framework.Abstractions;

namespace ZYC.Framework.Modules.Codex.Abstractions;

#pragma warning disable CS1591

public static class CodexModuleConstants
{
    public const string Host = "codex";

    public const string Title = "Codex";

    public const string Icon = Base64IconResources.ChatGPT;

    public const string WorkingDirectoryQueryName = "cwd";

    public const string RpcLogPath = "/rpc";

    /// <summary>The path prefix of thread tabs; the escaped thread id follows it.</summary>
    public const string ThreadPathPrefix = $"/{ThreadQueryName}/";

    public const string ThreadQueryName = "thread";

    /// <summary>Opens the working directory and thread list.</summary>
    public static Uri Uri => UriTools.CreateAppUri(Host);

    /// <summary>Opens the JSON-RPC log of the codex app-server connection.</summary>
    public static Uri RpcLogUri => UriTools.CreateAppUri(Host, RpcLogPath);

    /// <summary>Opens the JSON-RPC log filtered to one thread.</summary>
    public static Uri CreateRpcLogUri(string threadId)
    {
        return UriTools.CreateAppUri(Host, RpcLogPath,
            $"{ThreadQueryName}={System.Uri.EscapeDataString(threadId)}");
    }

    /// <summary>Opens the home page with the working directory selected for a new thread.</summary>
    public static Uri CreateNewThreadUri(string workingDirectory)
    {
        return UriTools.CreateAppUri(Host, "",
            $"{WorkingDirectoryQueryName}={System.Uri.EscapeDataString(workingDirectory)}");
    }

    /// <summary>Opens or focuses the tab for an existing thread.</summary>
    public static Uri CreateThreadUri(string threadId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(threadId);
        return UriTools.CreateAppUri(Host, ThreadPathPrefix + System.Uri.EscapeDataString(threadId));
    }
}