using ZYC.Framework.Modules.Codex.Abstractions;

namespace ZYC.Framework.Modules.Codex.Threads;

/// <summary>
///     A thread that waits for an approval, as listed in the status bar popup.
/// </summary>
internal record CodexApprovalThread(string ThreadId, string Title)
{
    public Uri Uri => CodexModuleConstants.CreateThreadUri(ThreadId);
}
