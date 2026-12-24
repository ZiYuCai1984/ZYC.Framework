using ZYC.Codex.Protocol;
using ZYC.Framework.Modules.Codex.Threads.Abstractions;

namespace ZYC.Framework.Modules.Codex.Abstractions;

/// <summary>
///     The shared codex app-server session. Connects on first use and reconnects on the next call after a disconnect.
/// </summary>
public interface ICodexSession
{
    /// <summary>
    ///     Finds a thread in the latest result of <see cref="ListThreadsAsync" /> without querying the server.
    /// </summary>
    /// <param name="threadId">The thread to find.</param>
    /// <returns>The thread summary, or <see langword="null" /> when the thread has not been listed.</returns>
    CodexThreadSummary? FindThread(string threadId);

    /// <summary>
    ///     Lists the threads that are not archived, across all pages. When there is more than one page, the first page is
    ///     returned immediately and the complete list follows.
    /// </summary>
    /// <param name="cancellationToken">Cancels this request without closing the shared session.</param>
    /// <returns>Snapshots of the thread list; each one replaces the previous one.</returns>
    IAsyncEnumerable<CodexThreadSummary[]> ListThreadsAsync(
        CancellationToken cancellationToken);

    /// <summary>
    ///     Observes the server notifications of one thread. Notifications are pushed off the UI thread and the
    ///     subscription spans reconnects.
    /// </summary>
    /// <param name="threadId">The thread to observe.</param>
    /// <returns>The notifications whose <c>params.threadId</c> is <paramref name="threadId" />.</returns>
    IObservable<CodexNotification> ObserveThread(string threadId);

    /// <summary>
    ///     Observes the approval requests of all threads, starting with the ones still waiting for an answer. Requests are
    ///     pushed off the UI thread and the subscription spans reconnects. Requests are declined while nothing subscribes.
    /// </summary>
    /// <returns>The approval requests; <see cref="CodexApprovalRequest.Decision" /> completes when one is settled.</returns>
    IObservable<CodexApprovalRequest> ObserveApprovals();

    /// <summary>
    ///     Lists the visible models across all pages. The result depends on the connection's account and provider.
    /// </summary>
    /// <param name="cancellationToken">Cancels this request without closing the shared session.</param>
    /// <returns>The models the server offers.</returns>
    Task<Model[]> ListModelsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    ///     Reads a thread with all its turns without loading it; call <see cref="ResumeThreadAsync" /> before sending.
    /// </summary>
    /// <param name="threadId">The thread to read.</param>
    /// <param name="cancellationToken">Cancels this request without closing the shared session.</param>
    /// <returns>The thread, including its turns and their items.</returns>
    Task<ThreadReadResponse> ReadThreadAsync(string threadId, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Loads a saved thread into the current connection so it accepts turns; also valid when already loaded.
    ///     Threads must be resumed again after a disconnect.
    /// </summary>
    /// <param name="threadId">The thread to resume.</param>
    /// <param name="excludeTurns">Leaves the turns out of the response, for views that already show them.</param>
    /// <param name="cancellationToken">Cancels this request without closing the shared session.</param>
    /// <returns>The resumed thread.</returns>
    Task<ThreadResumeResponse> ResumeThreadAsync(
        string threadId,
        bool excludeTurns = true,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Starts a turn. Returning only means the server accepted it; content arrives through
    ///     <see cref="ObserveThread" />, and the first notifications can arrive before this returns.
    /// </summary>
    /// <param name="threadId">A thread started or resumed on the current connection.</param>
    /// <param name="text">The user message.</param>
    /// <param name="model">The model for this and later turns, or null to keep the thread's model.</param>
    /// <param name="effort">The reasoning effort for this and later turns, or null to keep the thread's effort.</param>
    /// <param name="cancellationToken">Cancels this request without closing the shared session.</param>
    /// <returns>The started turn.</returns>
    Task<TurnStartResponse> SendAsync(
        string threadId,
        string text,
        string? model = null,
        string? effort = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Interrupts the thread's turn in progress; does nothing when there is none.
    /// </summary>
    /// <param name="threadId">The thread whose turn to interrupt.</param>
    /// <param name="cancellationToken">Cancels this request without closing the shared session.</param>
    Task InterruptAsync(string threadId, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Cancels a pending login.
    /// </summary>
    /// <param name="loginId">The login id returned by <see cref="StartLoginAsync" />.</param>
    /// <param name="cancellationToken">Cancels this request without closing the shared session.</param>
    Task CancelLoginAsync(string loginId, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Starts a ChatGPT login. Returning only means the login is pending; its result arrives through
    ///     <see cref="Event.CodexAccountChangedEvent" />.
    /// </summary>
    /// <param name="cancellationToken">Cancels this request without closing the shared session.</param>
    /// <returns>The pending login, including its id and the URL to open in a browser.</returns>
    Task<Chatgptv2LoginAccountResponse> StartLoginAsync(CancellationToken cancellationToken = default);

    /// <summary>
    ///     Reads the current account.
    /// </summary>
    /// <param name="cancellationToken">Cancels this request without closing the shared session.</param>
    /// <returns>The current account, or <see langword="null" /> when signed out.</returns>
    Task<Account?> ReadAccountAsync(CancellationToken cancellationToken = default);

    /// <summary>
    ///     Reads the current ChatGPT account's rate limits across all available quota windows.
    /// </summary>
    /// <param name="cancellationToken">Cancels this request without closing the shared session.</param>
    /// <returns>The account's rate limits, including per-limit snapshots when available.</returns>
    Task<GetAccountRateLimitsResponse> ReadRateLimitsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    ///     Signs out of the current account.
    /// </summary>
    /// <param name="cancellationToken">Cancels this request without closing the shared session.</param>
    Task LogoutAsync(CancellationToken cancellationToken = default);
}