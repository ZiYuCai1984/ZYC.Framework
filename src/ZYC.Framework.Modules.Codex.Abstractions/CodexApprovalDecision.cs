namespace ZYC.Framework.Modules.Codex.Abstractions;

/// <summary>
///     Specifies the answer to a <see cref="CodexApprovalRequest" />.
/// </summary>
public enum CodexApprovalDecision
{
    /// <summary>Accept this request only.</summary>
    Accept,

    /// <summary>Accept this request and similar ones for the rest of the session.</summary>
    AcceptForSession,

    /// <summary>Decline the request; the turn continues without it.</summary>
    Decline
}
