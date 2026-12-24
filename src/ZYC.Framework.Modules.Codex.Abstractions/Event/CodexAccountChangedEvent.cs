using ZYC.Codex.Protocol;

namespace ZYC.Framework.Modules.Codex.Abstractions.Event;

/// <summary>
///     Published when the Codex app-server reports an account update or a completed login,
///     or when a new connection requires an account refresh.
/// </summary>
public class CodexAccountChangedEvent
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="CodexAccountChangedEvent" /> class.
    /// </summary>
    /// <param name="loginCompleted">The login result, or <see langword="null" /> for an account update.</param>
    public CodexAccountChangedEvent(AccountLoginCompletedNotification? loginCompleted)
    {
        LoginCompleted = loginCompleted;
    }

    /// <summary>
    ///     Gets the login result, or <see langword="null" /> for other account refreshes.
    /// </summary>
    public AccountLoginCompletedNotification? LoginCompleted { get; }
}
