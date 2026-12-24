using ZYC.Codex.Protocol;

namespace ZYC.Framework.Modules.Codex.Accounts.Abstractions.Event;

/// <summary>
///     Published when the current Codex account has been read or cleared.
/// </summary>
public class CodexAccountUpdatedEvent
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="CodexAccountUpdatedEvent" /> class.
    /// </summary>
    /// <param name="account">The current account, or <see langword="null" /> when there is none.</param>
    public CodexAccountUpdatedEvent(Account? account)
    {
        Account = account;
    }

    /// <summary>
    ///     Gets the current account, or <see langword="null" /> when signed out or not yet read.
    /// </summary>
    public Account? Account { get; }
}
