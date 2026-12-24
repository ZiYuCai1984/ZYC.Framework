namespace ZYC.Framework.Modules.Codex.Abstractions;

/// <summary>
///     Specifies what a <see cref="CodexApprovalRequest" /> asks for.
/// </summary>
public enum CodexApprovalKind
{
    /// <summary>Run a command, or let it access the network.</summary>
    CommandExecution,

    /// <summary>Change files.</summary>
    FileChange
}
