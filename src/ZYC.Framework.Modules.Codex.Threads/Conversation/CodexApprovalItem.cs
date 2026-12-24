using ZYC.Framework.Modules.Codex.Abstractions;

namespace ZYC.Framework.Modules.Codex.Threads.Conversation;

/// <summary>
///     A pending approval as shown on the thread page.
/// </summary>
internal class CodexApprovalItem
{
    public CodexApprovalItem(CodexApprovalRequest request)
    {
        Request = request;
        Changes = request.Changes.Select(CodexFileChange.FromChange).ToArray();
    }

    public CodexApprovalRequest Request { get; }

    public CodexFileChange[] Changes { get; }
}
