namespace ZYC.Framework.Modules.Codex;

/// <summary>
///     A pending approval. The view answers with <see cref="Accept" />, <see cref="AcceptForSession" /> or
///     <see cref="Decline" />. <see cref="Decision" /> is canceled when the server withdraws the request or the
///     connection closes. <see cref="CodexSession" /> maps the protocol DTOs of both kinds.
/// </summary>
internal class CodexApprovalRequest
{
    public CodexApprovalRequest(
        CodexApprovalKind kind,
        string threadId,
        string turnId,
        string itemId,
        string? command,
        string? directory,
        string? reason)
    {
        Kind = kind;
        ThreadId = threadId;
        TurnId = turnId;
        ItemId = itemId;
        Command = command;
        Directory = directory;
        Reason = reason;
    }

    public CodexApprovalKind Kind { get; }

    public string ThreadId { get; }

    public string TurnId { get; }

    public string ItemId { get; }

    /// <summary>The command to run; command execution only.</summary>
    public string? Command { get; }

    /// <summary>The command's working directory, or the root a file change asks to write to.</summary>
    public string? Directory { get; }

    public string? Reason { get; }

    public Task<CodexApprovalDecision> Decision => DecisionSource.Task;

    private TaskCompletionSource<CodexApprovalDecision> DecisionSource { get; } =
        new(TaskCreationOptions.RunContinuationsAsynchronously);

    public void Accept()
    {
        DecisionSource.TrySetResult(CodexApprovalDecision.Accept);
    }

    public void AcceptForSession()
    {
        DecisionSource.TrySetResult(CodexApprovalDecision.AcceptForSession);
    }

    public void Decline()
    {
        DecisionSource.TrySetResult(CodexApprovalDecision.Decline);
    }

    public void Expire()
    {
        DecisionSource.TrySetCanceled();
    }
}
