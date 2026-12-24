using ZYC.Codex.Protocol;

namespace ZYC.Framework.Modules.Codex.Abstractions;

/// <summary>
///     An approval the server waits for. It is answered with <see cref="Accept" />, <see cref="AcceptForSession" /> or
///     <see cref="Decline" />; only the first answer counts.
/// </summary>
public class CodexApprovalRequest
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="CodexApprovalRequest" /> class.
    /// </summary>
    /// <param name="kind">What the request asks for.</param>
    /// <param name="threadId">The thread that waits for the answer.</param>
    /// <param name="turnId">The turn that waits for the answer.</param>
    /// <param name="itemId">The command or file change item the request belongs to.</param>
    /// <param name="command">The command to run, or <see langword="null" />.</param>
    /// <param name="network">The network access asked for, or <see langword="null" />.</param>
    /// <param name="changes">The file changes to apply; empty for commands.</param>
    /// <param name="directory">The working directory or write root, or <see langword="null" />.</param>
    /// <param name="reason">The reason given by the server, or <see langword="null" />.</param>
    public CodexApprovalRequest(
        CodexApprovalKind kind,
        string threadId,
        string turnId,
        string itemId,
        string? command,
        NetworkApprovalContext? network,
        FileUpdateChange[] changes,
        string? directory,
        string? reason)
    {
        Kind = kind;
        ThreadId = threadId;
        TurnId = turnId;
        ItemId = itemId;
        Command = command;
        Network = network;
        Changes = changes;
        Directory = directory;
        Reason = reason;
    }

    /// <summary>Gets what the request asks for.</summary>
    public CodexApprovalKind Kind { get; }

    /// <summary>Gets the id of the thread that waits for the answer.</summary>
    public string ThreadId { get; }

    /// <summary>Gets the id of the turn that waits for the answer.</summary>
    public string TurnId { get; }

    /// <summary>Gets the id of the command or file change item the request belongs to.</summary>
    public string ItemId { get; }

    /// <summary>Gets the command to run; command execution only.</summary>
    public string? Command { get; }

    /// <summary>Gets the network access a command asks for; command execution only.</summary>
    public NetworkApprovalContext? Network { get; }

    /// <summary>Gets the changes to apply; file changes only.</summary>
    public FileUpdateChange[] Changes { get; }

    /// <summary>Gets the command's working directory, or the root a file change asks to write to.</summary>
    public string? Directory { get; }

    /// <summary>Gets the reason given by the server.</summary>
    public string? Reason { get; }

    /// <summary>
    ///     Gets the answer. Canceled when the server withdraws the request or the connection closes.
    /// </summary>
    public Task<CodexApprovalDecision> Decision => DecisionSource.Task;

    private TaskCompletionSource<CodexApprovalDecision> DecisionSource { get; } =
        new(TaskCreationOptions.RunContinuationsAsynchronously);

    /// <summary>
    ///     Accepts this request only.
    /// </summary>
    public void Accept()
    {
        DecisionSource.TrySetResult(CodexApprovalDecision.Accept);
    }

    /// <summary>
    ///     Accepts this request and similar ones for the rest of the session.
    /// </summary>
    public void AcceptForSession()
    {
        DecisionSource.TrySetResult(CodexApprovalDecision.AcceptForSession);
    }

    /// <summary>
    ///     Declines the request.
    /// </summary>
    public void Decline()
    {
        DecisionSource.TrySetResult(CodexApprovalDecision.Decline);
    }

    /// <summary>
    ///     Ends the request without an answer. Called by the session when the server no longer waits for one.
    /// </summary>
    public void Expire()
    {
        DecisionSource.TrySetCanceled();
    }
}
